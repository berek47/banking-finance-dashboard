using BankingSystem.Api.Data;
using BankingSystem.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BankingSystem.Api.Controllers;

[ApiController]
[Route("api/reports")]
public class ReportsController(BankingDbContext dbContext) : ControllerBase
{
    [HttpGet("cash-flow")]
    public async Task<IActionResult> GetCashFlowReport(
        [FromQuery] Guid userId,
        [FromQuery] DateTimeOffset? from,
        [FromQuery] DateTimeOffset? to,
        CancellationToken cancellationToken)
    {
        var startDate = from ?? DateTimeOffset.UtcNow.AddMonths(-1);
        var endDate = to ?? DateTimeOffset.UtcNow;

        var accountIds = await dbContext.BankAccounts
            .AsNoTracking()
            .Where(account => account.UserId == userId)
            .Select(account => account.Id)
            .ToListAsync(cancellationToken);

        var transactions = await dbContext.Transactions
            .AsNoTracking()
            .Where(transaction =>
                accountIds.Contains(transaction.BankAccountId) &&
                transaction.OccurredAt >= startDate &&
                transaction.OccurredAt <= endDate)
            .ToListAsync(cancellationToken);

        var credits = transactions
            .Where(transaction => transaction.Direction == TransactionDirection.Credit)
            .Sum(transaction => transaction.Amount);

        var debits = transactions
            .Where(transaction => transaction.Direction == TransactionDirection.Debit)
            .Sum(transaction => transaction.Amount);

        var categoryBreakdown = transactions
            .GroupBy(transaction => new { transaction.Direction, transaction.Category })
            .Select(group => new
            {
                direction = group.Key.Direction,
                category = group.Key.Category,
                total = group.Sum(transaction => transaction.Amount)
            })
            .OrderByDescending(group => group.total)
            .ToList();

        return Ok(new
        {
            userId,
            from = startDate,
            to = endDate,
            totalCredits = credits,
            totalDebits = debits,
            netCashFlow = credits - debits,
            categoryBreakdown
        });
    }
}

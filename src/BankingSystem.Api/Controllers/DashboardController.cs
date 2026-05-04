using BankingSystem.Api.Data;
using BankingSystem.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BankingSystem.Api.Controllers;

[ApiController]
[Route("api/dashboard")]
public class DashboardController(BankingDbContext dbContext) : ControllerBase
{
    [HttpGet("{userId:guid}")]
    public async Task<IActionResult> GetDashboard(Guid userId, CancellationToken cancellationToken)
    {
        var user = await dbContext.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == userId, cancellationToken);

        if (user is null)
        {
            return NotFound();
        }

        var accounts = await dbContext.BankAccounts
            .AsNoTracking()
            .Where(account => account.UserId == userId)
            .ToListAsync(cancellationToken);

        var accountIds = accounts.Select(account => account.Id).ToArray();

        var recentTransactions = await dbContext.Transactions
            .AsNoTracking()
            .Where(transaction => accountIds.Contains(transaction.BankAccountId))
            .OrderByDescending(transaction => transaction.OccurredAt)
            .Take(10)
            .Select(transaction => new
            {
                transaction.Id,
                transaction.Name,
                transaction.Category,
                transaction.Amount,
                transaction.Direction,
                transaction.OccurredAt,
                accountName = transaction.BankAccount!.Name
            })
            .ToListAsync(cancellationToken);

        var spendingByCategory = await dbContext.Transactions
            .AsNoTracking()
            .Where(transaction =>
                accountIds.Contains(transaction.BankAccountId) &&
                transaction.Direction == TransactionDirection.Debit)
            .GroupBy(transaction => transaction.Category)
            .Select(group => new
            {
                category = group.Key,
                total = group.Sum(transaction => transaction.Amount)
            })
            .OrderByDescending(group => group.total)
            .Take(5)
            .ToListAsync(cancellationToken);

        return Ok(new
        {
            user = new
            {
                user.Id,
                user.FirstName,
                user.LastName,
                user.Email
            },
            totalBanks = accounts.Count,
            totalCurrentBalance = accounts.Sum(account => account.CurrentBalance),
            totalAvailableBalance = accounts.Sum(account => account.AvailableBalance),
            accounts,
            recentTransactions,
            spendingByCategory
        });
    }
}

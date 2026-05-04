using BankingSystem.Api.Data;
using BankingSystem.Api.Extensions;
using BankingSystem.Api.Models;
using BankingSystem.Api.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BankingSystem.Api.Controllers;

[Authorize]
[Route("reports")]
public class ReportsPageController(BankingDbContext dbContext) : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index(DateTimeOffset? from, DateTimeOffset? to, CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        var startDate = from?.Date
            ?? new DateTimeOffset(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1, 0, 0, 0, TimeSpan.Zero);
        var endDate = to is { } selectedTo
            ? selectedTo.Date.AddDays(1).AddTicks(-1)
            : DateTimeOffset.UtcNow;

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

        var model = new ReportsViewModel
        {
            From = startDate,
            To = endDate,
            TotalCredits = transactions.Where(transaction => transaction.Direction == TransactionDirection.Credit).Sum(transaction => transaction.Amount),
            TotalDebits = transactions.Where(transaction => transaction.Direction == TransactionDirection.Debit).Sum(transaction => transaction.Amount),
            CategoryBreakdown = transactions
                .GroupBy(transaction => transaction.Category)
                .Select(group => new CategorySpendViewModel
                {
                    Category = group.Key,
                    Total = group.Sum(transaction => transaction.Amount)
                })
                .OrderByDescending(item => item.Total)
                .ToList()
        };

        model.NetCashFlow = model.TotalCredits - model.TotalDebits;

        return View(model);
    }
}

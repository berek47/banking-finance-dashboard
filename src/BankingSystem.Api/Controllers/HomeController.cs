using BankingSystem.Api.Data;
using BankingSystem.Api.Extensions;
using BankingSystem.Api.Models;
using BankingSystem.Api.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BankingSystem.Api.Controllers;

[Authorize]
public class HomeController(BankingDbContext dbContext) : Controller
{
    [HttpGet("/")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        var user = await dbContext.Users.AsNoTracking().FirstAsync(item => item.Id == userId, cancellationToken);
        var accounts = await dbContext.BankAccounts
            .AsNoTracking()
            .Where(account => account.UserId == userId)
            .OrderByDescending(account => account.CurrentBalance)
            .ToListAsync(cancellationToken);

        var accountIds = accounts.Select(account => account.Id).ToArray();

        var recentTransactions = await dbContext.Transactions
            .AsNoTracking()
            .Include(item => item.BankAccount)
            .Where(transaction => accountIds.Contains(transaction.BankAccountId))
            .OrderByDescending(transaction => transaction.OccurredAt)
            .Take(8)
            .ToListAsync(cancellationToken);

        var spendingByCategory = await dbContext.Transactions
            .AsNoTracking()
            .Where(transaction =>
                accountIds.Contains(transaction.BankAccountId) &&
                transaction.Direction == TransactionDirection.Debit)
            .GroupBy(transaction => transaction.Category)
            .Select(group => new CategorySpendViewModel
            {
                Category = group.Key,
                Total = group.Sum(transaction => transaction.Amount)
            })
            .OrderByDescending(item => item.Total)
            .Take(6)
            .ToListAsync(cancellationToken);

        var viewModel = new HomeViewModel
        {
            UserDisplayName = $"{user.FirstName} {user.LastName}",
            TotalBanks = accounts.Count,
            TotalCurrentBalance = accounts.Sum(account => account.CurrentBalance),
            TotalAvailableBalance = accounts.Sum(account => account.AvailableBalance),
            Accounts = accounts.Select(account => new AccountCardViewModel
            {
                Id = account.Id,
                Name = account.Name,
                InstitutionName = account.InstitutionName,
                Mask = account.Mask,
                AccountType = account.AccountType.ToString(),
                Currency = account.Currency,
                CurrentBalance = account.CurrentBalance,
                AvailableBalance = account.AvailableBalance,
                ShareableId = account.ShareableId
            }).ToList(),
            RecentTransactions = recentTransactions.Select(transaction => new TransactionListItemViewModel
            {
                Id = transaction.Id,
                BankAccountId = transaction.BankAccountId,
                AccountName = transaction.BankAccount?.Name ?? string.Empty,
                Name = transaction.Name,
                Category = transaction.Category,
                Channel = transaction.Channel,
                Direction = transaction.Direction.ToString(),
                Counterparty = transaction.Counterparty ?? "-",
                Amount = transaction.Amount,
                IsPending = transaction.IsPending,
                OccurredAt = transaction.OccurredAt
            }).ToList(),
            SpendingByCategory = spendingByCategory
        };

        return View(viewModel);
    }
}

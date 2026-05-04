using BankingSystem.Api.Data;
using BankingSystem.Api.Extensions;
using BankingSystem.Api.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BankingSystem.Api.Controllers;

[Authorize]
[Route("transactions")]
public class LedgerController(BankingDbContext dbContext) : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index(Guid? accountId, int page = 1, int pageSize = 12, CancellationToken cancellationToken = default)
    {
        var userId = User.GetUserId();
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 50);

        var accounts = await dbContext.BankAccounts
            .AsNoTracking()
            .Where(account => account.UserId == userId)
            .OrderBy(account => account.Name)
            .ToListAsync(cancellationToken);

        var accountIds = accounts.Select(account => account.Id).ToArray();

        var query = dbContext.Transactions
            .AsNoTracking()
            .Include(transaction => transaction.BankAccount)
            .Where(transaction => accountIds.Contains(transaction.BankAccountId));

        if (accountId.HasValue)
        {
            query = query.Where(transaction => transaction.BankAccountId == accountId.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var transactions = await query
            .OrderByDescending(transaction => transaction.OccurredAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var viewModel = new TransactionsPageViewModel
        {
            SelectedAccountId = accountId,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            Accounts = accounts.Select(account => new AccountSelectorViewModel
            {
                Id = account.Id,
                Name = account.Name
            }).ToList(),
            Transactions = transactions.Select(transaction => new TransactionListItemViewModel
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
            }).ToList()
        };

        return View(viewModel);
    }
}

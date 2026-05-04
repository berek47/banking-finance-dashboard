using BankingSystem.Api.Data;
using BankingSystem.Api.Extensions;
using BankingSystem.Api.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BankingSystem.Api.Controllers;

[Authorize]
[Route("accounts")]
public class BankAccountsController(BankingDbContext dbContext) : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        var accounts = await dbContext.BankAccounts
            .AsNoTracking()
            .Where(account => account.UserId == userId)
            .OrderByDescending(account => account.CurrentBalance)
            .ToListAsync(cancellationToken);

        var viewModel = accounts.Select(account => new AccountCardViewModel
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
        }).ToList();

        return View(viewModel);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Details(Guid id, CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        var account = await dbContext.BankAccounts
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == id && item.UserId == userId, cancellationToken);

        if (account is null)
        {
            return NotFound();
        }

        var transactions = await dbContext.Transactions
            .AsNoTracking()
            .Where(transaction => transaction.BankAccountId == id)
            .OrderByDescending(transaction => transaction.OccurredAt)
            .Take(20)
            .ToListAsync(cancellationToken);

        var viewModel = new AccountDetailsViewModel
        {
            Account = new AccountCardViewModel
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
            },
            Transactions = transactions.Select(transaction => new TransactionListItemViewModel
            {
                Id = transaction.Id,
                BankAccountId = transaction.BankAccountId,
                AccountName = account.Name,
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

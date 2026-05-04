using BankingSystem.Api.Data;
using BankingSystem.Api.Extensions;
using BankingSystem.Api.Models;
using BankingSystem.Api.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace BankingSystem.Api.Controllers;

[Authorize]
[Route("transfers")]
public class TransfersPageController(BankingDbContext dbContext) : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        return View(await BuildViewModelAsync(User.GetUserId(), new CreateTransferPageModel(), cancellationToken));
    }

    [HttpPost("")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind(Prefix = "Form")] CreateTransferPageModel model, CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();

        if (!ModelState.IsValid)
        {
            return View("Index", await BuildViewModelAsync(userId, model, cancellationToken));
        }

        var sourceAccount = await dbContext.BankAccounts.FirstOrDefaultAsync(
            account => account.Id == model.SourceAccountId && account.UserId == userId,
            cancellationToken);

        var destinationAccount = await dbContext.BankAccounts
            .Include(account => account.User)
            .FirstOrDefaultAsync(account => account.Id == model.DestinationAccountId && account.UserId != userId, cancellationToken);

        if (sourceAccount is null || destinationAccount is null || destinationAccount.User is null)
        {
            ModelState.AddModelError(string.Empty, "Select valid source and destination accounts.");
            return View("Index", await BuildViewModelAsync(userId, model, cancellationToken));
        }

        if (sourceAccount.AvailableBalance < model.Amount)
        {
            ModelState.AddModelError(nameof(model.Amount), "Insufficient available balance.");
            return View("Index", await BuildViewModelAsync(userId, model, cancellationToken));
        }

        IDbContextTransaction? transaction = null;

        if (dbContext.Database.IsRelational())
        {
            transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);
        }

        var transfer = new TransferRecord
        {
            SenderUserId = userId,
            ReceiverUserId = destinationAccount.UserId,
            SourceAccountId = sourceAccount.Id,
            DestinationAccountId = destinationAccount.Id,
            Amount = model.Amount,
            Memo = model.Memo?.Trim(),
            Status = TransferStatus.Completed,
            CompletedAt = DateTimeOffset.UtcNow
        };

        sourceAccount.CurrentBalance -= model.Amount;
        sourceAccount.AvailableBalance -= model.Amount;
        destinationAccount.CurrentBalance += model.Amount;
        destinationAccount.AvailableBalance += model.Amount;

        dbContext.Transfers.Add(transfer);
        dbContext.Transactions.AddRange(
            new TransactionRecord
            {
                BankAccountId = sourceAccount.Id,
                Transfer = transfer,
                Name = "Funds transfer sent",
                Category = "Transfer",
                Channel = "internal-transfer",
                Amount = model.Amount,
                Direction = TransactionDirection.Debit,
                Source = TransactionSource.Transfer,
                Counterparty = destinationAccount.Name
            },
            new TransactionRecord
            {
                BankAccountId = destinationAccount.Id,
                Transfer = transfer,
                Name = "Funds transfer received",
                Category = "Transfer",
                Channel = "internal-transfer",
                Amount = model.Amount,
                Direction = TransactionDirection.Credit,
                Source = TransactionSource.Transfer,
                Counterparty = sourceAccount.Name
            });

        await dbContext.SaveChangesAsync(cancellationToken);
        if (transaction is not null)
        {
            await transaction.CommitAsync(cancellationToken);
            await transaction.DisposeAsync();
        }

        TempData["SuccessMessage"] = "Transfer completed successfully.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<TransferPageViewModel> BuildViewModelAsync(Guid userId, CreateTransferPageModel form, CancellationToken cancellationToken)
    {
        var sourceAccounts = await dbContext.BankAccounts
            .AsNoTracking()
            .Where(account => account.UserId == userId)
            .OrderBy(account => account.Name)
            .ToListAsync(cancellationToken);

        var destinationAccounts = await dbContext.BankAccounts
            .AsNoTracking()
            .Include(account => account.User)
            .Where(account => account.UserId != userId)
            .OrderBy(account => account.User!.FirstName)
            .ThenBy(account => account.Name)
            .ToListAsync(cancellationToken);

        var transfers = await dbContext.Transfers
            .AsNoTracking()
            .Include(transfer => transfer.SourceAccount)
            .Include(transfer => transfer.DestinationAccount)
            .Where(transfer => transfer.SenderUserId == userId || transfer.ReceiverUserId == userId)
            .OrderByDescending(transfer => transfer.CreatedAt)
            .Take(12)
            .ToListAsync(cancellationToken);

        return new TransferPageViewModel
        {
            Form = form,
            SourceAccounts = sourceAccounts.Select(account => new AccountSelectorViewModel
            {
                Id = account.Id,
                Name = $"{account.Name} ({account.Mask})"
            }).ToList(),
            DestinationAccounts = destinationAccounts.Select(account => new TransferRecipientViewModel
            {
                AccountId = account.Id,
                UserId = account.UserId,
                Label = $"{account.User!.FirstName} {account.User.LastName} · {account.Name} ({account.Mask})"
            }).ToList(),
            RecentTransfers = transfers.Select(transfer => new TransferListItemViewModel
            {
                ReferenceCode = transfer.ReferenceCode,
                SourceAccountName = transfer.SourceAccount?.Name ?? string.Empty,
                DestinationAccountName = transfer.DestinationAccount?.Name ?? string.Empty,
                Status = transfer.Status.ToString(),
                Amount = transfer.Amount,
                Memo = transfer.Memo,
                CreatedAt = transfer.CreatedAt
            }).ToList()
        };
    }
}

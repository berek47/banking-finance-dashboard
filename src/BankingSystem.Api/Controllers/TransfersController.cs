using BankingSystem.Api.Contracts;
using BankingSystem.Api.Data;
using BankingSystem.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace BankingSystem.Api.Controllers;

[ApiController]
[Route("api/transfers")]
public class TransfersController(BankingDbContext dbContext) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetTransfers([FromQuery] Guid? userId, CancellationToken cancellationToken)
    {
        var query = dbContext.Transfers
            .AsNoTracking()
            .Include(transfer => transfer.SourceAccount)
            .Include(transfer => transfer.DestinationAccount)
            .AsQueryable();

        if (userId.HasValue)
        {
            query = query.Where(transfer =>
                transfer.SenderUserId == userId.Value || transfer.ReceiverUserId == userId.Value);
        }

        var transfers = await query
            .OrderByDescending(transfer => transfer.CreatedAt)
            .ToListAsync(cancellationToken);

        return Ok(transfers);
    }

    [HttpPost]
    public async Task<IActionResult> CreateTransfer([FromBody] CreateTransferRequest request, CancellationToken cancellationToken)
    {
        if (request.Amount <= 0)
        {
            return BadRequest(new { message = "Transfer amount must be greater than zero." });
        }

        var sourceAccount = await dbContext.BankAccounts.FirstOrDefaultAsync(item => item.Id == request.SourceAccountId, cancellationToken);
        var destinationAccount = await dbContext.BankAccounts.FirstOrDefaultAsync(item => item.Id == request.DestinationAccountId, cancellationToken);

        if (sourceAccount is null || destinationAccount is null)
        {
            return BadRequest(new { message = "Both source and destination accounts are required." });
        }

        if (sourceAccount.UserId != request.SenderUserId || destinationAccount.UserId != request.ReceiverUserId)
        {
            return BadRequest(new { message = "Account ownership does not match the provided users." });
        }

        if (sourceAccount.AvailableBalance < request.Amount)
        {
            return BadRequest(new { message = "Insufficient available balance." });
        }

        IDbContextTransaction? databaseTransaction = null;

        if (dbContext.Database.IsRelational())
        {
            databaseTransaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);
        }

        var transfer = new TransferRecord
        {
            SenderUserId = request.SenderUserId,
            ReceiverUserId = request.ReceiverUserId,
            SourceAccountId = request.SourceAccountId,
            DestinationAccountId = request.DestinationAccountId,
            Amount = request.Amount,
            Memo = request.Memo?.Trim(),
            Status = TransferStatus.Completed,
            CompletedAt = DateTimeOffset.UtcNow
        };

        sourceAccount.CurrentBalance -= request.Amount;
        sourceAccount.AvailableBalance -= request.Amount;

        destinationAccount.CurrentBalance += request.Amount;
        destinationAccount.AvailableBalance += request.Amount;

        dbContext.Transfers.Add(transfer);

        dbContext.Transactions.AddRange(
            new TransactionRecord
            {
                BankAccountId = sourceAccount.Id,
                Transfer = transfer,
                Name = "Funds transfer sent",
                Category = "Transfer",
                Channel = "internal-transfer",
                Amount = request.Amount,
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
                Amount = request.Amount,
                Direction = TransactionDirection.Credit,
                Source = TransactionSource.Transfer,
                Counterparty = sourceAccount.Name
            });

        await dbContext.SaveChangesAsync(cancellationToken);
        if (databaseTransaction is not null)
        {
            await databaseTransaction.CommitAsync(cancellationToken);
            await databaseTransaction.DisposeAsync();
        }

        return CreatedAtAction(nameof(GetTransfers), new { userId = request.SenderUserId }, transfer);
    }
}

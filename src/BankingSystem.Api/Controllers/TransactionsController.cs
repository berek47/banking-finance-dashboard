using BankingSystem.Api.Contracts;
using BankingSystem.Api.Data;
using BankingSystem.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BankingSystem.Api.Controllers;

[ApiController]
[Route("api/transactions")]
public class TransactionsController(BankingDbContext dbContext) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetTransactions(
        [FromQuery] Guid? accountId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = dbContext.Transactions
            .AsNoTracking()
            .Include(transaction => transaction.BankAccount)
            .AsQueryable();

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

        return Ok(new
        {
            page,
            pageSize,
            totalCount,
            transactions
        });
    }

    [HttpPost]
    public async Task<IActionResult> CreateTransaction([FromBody] CreateTransactionRequest request, CancellationToken cancellationToken)
    {
        var account = await dbContext.BankAccounts.FirstOrDefaultAsync(item => item.Id == request.BankAccountId, cancellationToken);
        if (account is null)
        {
            return BadRequest(new { message = "The specified bank account does not exist." });
        }

        var transaction = new TransactionRecord
        {
            BankAccountId = request.BankAccountId,
            Name = request.Name.Trim(),
            Category = request.Category.Trim(),
            Channel = request.Channel.Trim(),
            Amount = request.Amount,
            Direction = request.Direction,
            Source = request.Source,
            IsPending = request.IsPending,
            Counterparty = request.Counterparty?.Trim(),
            OccurredAt = request.OccurredAt ?? DateTimeOffset.UtcNow
        };

        if (!transaction.IsPending)
        {
            if (transaction.Direction == TransactionDirection.Debit)
            {
                account.CurrentBalance -= transaction.Amount;
                account.AvailableBalance -= transaction.Amount;
            }
            else
            {
                account.CurrentBalance += transaction.Amount;
                account.AvailableBalance += transaction.Amount;
            }
        }

        dbContext.Transactions.Add(transaction);
        await dbContext.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(nameof(GetTransactions), new { accountId = request.BankAccountId }, transaction);
    }
}

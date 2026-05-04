using BankingSystem.Api.Contracts;
using BankingSystem.Api.Data;
using BankingSystem.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BankingSystem.Api.Controllers;

[ApiController]
[Route("api/accounts")]
public class AccountsController(BankingDbContext dbContext) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAccounts([FromQuery] Guid? userId, CancellationToken cancellationToken)
    {
        var query = dbContext.BankAccounts
            .AsNoTracking()
            .Include(account => account.User)
            .AsQueryable();

        if (userId.HasValue)
        {
            query = query.Where(account => account.UserId == userId.Value);
        }

        var accounts = await query
            .OrderByDescending(account => account.CurrentBalance)
            .ToListAsync(cancellationToken);

        return Ok(accounts);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetAccount(Guid id, CancellationToken cancellationToken)
    {
        var account = await dbContext.BankAccounts
            .AsNoTracking()
            .Include(item => item.Transactions.OrderByDescending(transaction => transaction.OccurredAt).Take(25))
            .FirstOrDefaultAsync(item => item.Id == id, cancellationToken);

        return account is null ? NotFound() : Ok(account);
    }

    [HttpPost]
    public async Task<IActionResult> CreateAccount([FromBody] CreateBankAccountRequest request, CancellationToken cancellationToken)
    {
        var userExists = await dbContext.Users.AnyAsync(user => user.Id == request.UserId, cancellationToken);
        if (!userExists)
        {
            return BadRequest(new { message = "The specified user does not exist." });
        }

        var account = new BankAccount
        {
            UserId = request.UserId,
            Name = request.Name.Trim(),
            OfficialName = request.OfficialName.Trim(),
            InstitutionName = request.InstitutionName.Trim(),
            Mask = request.Mask.Trim(),
            AccountType = request.AccountType,
            Subtype = request.Subtype.Trim(),
            CurrentBalance = request.CurrentBalance,
            AvailableBalance = request.AvailableBalance,
            Currency = request.Currency.Trim().ToUpperInvariant()
        };

        dbContext.BankAccounts.Add(account);
        await dbContext.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(nameof(GetAccount), new { id = account.Id }, account);
    }
}

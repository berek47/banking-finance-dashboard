using BankingSystem.Api.Controllers;
using BankingSystem.Api.Contracts;
using BankingSystem.Api.Data;
using BankingSystem.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace BankingSystem.Api.Tests;

public class TransfersControllerTests
{
    [Fact]
    public async Task CreateTransfer_UpdatesBalances_AndCreatesLedgerEntries()
    {
        var options = new DbContextOptionsBuilder<BankingDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .ConfigureWarnings(warnings => warnings.Ignore(InMemoryEventId.TransactionIgnoredWarning))
            .Options;

        await using var dbContext = new BankingDbContext(options);

        var sender = new AppUser
        {
            Email = "sender@test.local",
            FirstName = "Sender",
            LastName = "User",
            PasswordHash = "hash"
        };

        var receiver = new AppUser
        {
            Email = "receiver@test.local",
            FirstName = "Receiver",
            LastName = "User",
            PasswordHash = "hash"
        };

        var sourceAccount = new BankAccount
        {
            UserId = sender.Id,
            Name = "Source",
            OfficialName = "Source Operating",
            InstitutionName = "Atlas",
            Mask = "1111",
            AccountType = AccountType.Depository,
            Subtype = "checking",
            CurrentBalance = 5000m,
            AvailableBalance = 5000m,
            Currency = "USD",
            ShareableId = "SRC-001"
        };

        var destinationAccount = new BankAccount
        {
            UserId = receiver.Id,
            Name = "Destination",
            OfficialName = "Destination Revenue",
            InstitutionName = "Atlas",
            Mask = "2222",
            AccountType = AccountType.Depository,
            Subtype = "checking",
            CurrentBalance = 1500m,
            AvailableBalance = 1500m,
            Currency = "USD",
            ShareableId = "DST-001"
        };

        dbContext.Users.AddRange(sender, receiver);
        dbContext.BankAccounts.AddRange(sourceAccount, destinationAccount);
        await dbContext.SaveChangesAsync();

        var controller = new TransfersController(dbContext);

        var result = await controller.CreateTransfer(
            new CreateTransferRequest(
                sender.Id,
                receiver.Id,
                sourceAccount.Id,
                destinationAccount.Id,
                725m,
                "Settlement"),
            CancellationToken.None);

        var createdResult = Assert.IsType<CreatedAtActionResult>(result);
        Assert.Equal(nameof(TransfersController.GetTransfers), createdResult.ActionName);

        var reloadedSource = await dbContext.BankAccounts.SingleAsync(account => account.Id == sourceAccount.Id);
        var reloadedDestination = await dbContext.BankAccounts.SingleAsync(account => account.Id == destinationAccount.Id);

        Assert.Equal(4275m, reloadedSource.CurrentBalance);
        Assert.Equal(4275m, reloadedSource.AvailableBalance);
        Assert.Equal(2225m, reloadedDestination.CurrentBalance);
        Assert.Equal(2225m, reloadedDestination.AvailableBalance);
        Assert.Equal(1, await dbContext.Transfers.CountAsync());
        Assert.Equal(2, await dbContext.Transactions.CountAsync());
    }
}

using BankingSystem.Api.Controllers;
using BankingSystem.Api.Data;
using BankingSystem.Api.Models;
using BankingSystem.Api.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace BankingSystem.Api.Tests;

public class TransfersPageControllerTests
{
    [Fact]
    public async Task Create_ValidTransfer_RedirectsWithSuccessMessage_AndPersistsMovement()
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
            Name = "Source Rail",
            OfficialName = "Source Operating",
            InstitutionName = "Atlas",
            Mask = "1111",
            AccountType = AccountType.Depository,
            Subtype = "checking",
            CurrentBalance = 5000m,
            AvailableBalance = 5000m,
            Currency = "ETB",
            ShareableId = "SRC-001"
        };

        var destinationAccount = new BankAccount
        {
            UserId = receiver.Id,
            Name = "Destination Rail",
            OfficialName = "Destination Revenue",
            InstitutionName = "Atlas",
            Mask = "2222",
            AccountType = AccountType.Depository,
            Subtype = "checking",
            CurrentBalance = 1500m,
            AvailableBalance = 1500m,
            Currency = "ETB",
            ShareableId = "DST-001"
        };

        dbContext.Users.AddRange(sender, receiver);
        dbContext.BankAccounts.AddRange(sourceAccount, destinationAccount);
        await dbContext.SaveChangesAsync();

        var controller = new TransfersPageController(dbContext);
        ControllerTestHelpers.SetAuthenticatedUser(controller, sender.Id, sender.Email, $"{sender.FirstName} {sender.LastName}");
        ControllerTestHelpers.SetTempData(controller);

        var result = await controller.Create(new CreateTransferPageModel
        {
            SourceAccountId = sourceAccount.Id,
            DestinationAccountId = destinationAccount.Id,
            Amount = 100m,
            Memo = "Regression check"
        }, CancellationToken.None);

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal(nameof(TransfersPageController.Index), redirect.ActionName);
        Assert.Equal("Transfer completed successfully.", controller.TempData["SuccessMessage"]);

        var reloadedSource = await dbContext.BankAccounts.SingleAsync(account => account.Id == sourceAccount.Id);
        var reloadedDestination = await dbContext.BankAccounts.SingleAsync(account => account.Id == destinationAccount.Id);

        Assert.Equal(4900m, reloadedSource.CurrentBalance);
        Assert.Equal(4900m, reloadedSource.AvailableBalance);
        Assert.Equal(1600m, reloadedDestination.CurrentBalance);
        Assert.Equal(1600m, reloadedDestination.AvailableBalance);
        Assert.Equal(1, await dbContext.Transfers.CountAsync());
        Assert.Equal(2, await dbContext.Transactions.CountAsync());
    }
}


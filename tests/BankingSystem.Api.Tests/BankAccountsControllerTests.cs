using BankingSystem.Api.Controllers;
using BankingSystem.Api.Data;
using BankingSystem.Api.Models;
using BankingSystem.Api.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BankingSystem.Api.Tests;

public class BankAccountsControllerTests
{
    [Fact]
    public async Task Index_ReturnsOnlyAuthenticatedUsersAccounts_InBalanceOrder()
    {
        var options = new DbContextOptionsBuilder<BankingDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        await using var dbContext = new BankingDbContext(options);

        var operatorUser = new AppUser
        {
            Email = "operator@test.local",
            FirstName = "Aster",
            LastName = "Bekele",
            PasswordHash = "hash"
        };

        var otherUser = new AppUser
        {
            Email = "other@test.local",
            FirstName = "Other",
            LastName = "User",
            PasswordHash = "hash"
        };

        dbContext.Users.AddRange(operatorUser, otherUser);
        dbContext.BankAccounts.AddRange(
            new BankAccount
            {
                UserId = operatorUser.Id,
                Name = "Payroll Float",
                OfficialName = "Payroll Float",
                InstitutionName = "Atlas Treasury",
                Mask = "9144",
                AccountType = AccountType.Depository,
                Subtype = "checking",
                CurrentBalance = 5000m,
                AvailableBalance = 4800m,
                Currency = "ETB",
                ShareableId = "OPS-002"
            },
            new BankAccount
            {
                UserId = operatorUser.Id,
                Name = "Operations Reserve",
                OfficialName = "Operations Reserve",
                InstitutionName = "Atlas Treasury",
                Mask = "4182",
                AccountType = AccountType.Depository,
                Subtype = "checking",
                CurrentBalance = 9000m,
                AvailableBalance = 8800m,
                Currency = "ETB",
                ShareableId = "OPS-001"
            },
            new BankAccount
            {
                UserId = otherUser.Id,
                Name = "Foreign Account",
                OfficialName = "Foreign Account",
                InstitutionName = "Other Bank",
                Mask = "0001",
                AccountType = AccountType.Depository,
                Subtype = "checking",
                CurrentBalance = 99999m,
                AvailableBalance = 99999m,
                Currency = "ETB",
                ShareableId = "OTHER-001"
            });

        await dbContext.SaveChangesAsync();

        var controller = new BankAccountsController(dbContext);
        ControllerTestHelpers.SetAuthenticatedUser(controller, operatorUser.Id, operatorUser.Email, $"{operatorUser.FirstName} {operatorUser.LastName}");

        var result = await controller.Index(CancellationToken.None);

        var view = Assert.IsType<ViewResult>(result);
        var model = Assert.IsType<List<AccountCardViewModel>>(view.Model);

        Assert.Equal(2, model.Count);
        Assert.Equal("Operations Reserve", model[0].Name);
        Assert.Equal("Payroll Float", model[1].Name);
        Assert.DoesNotContain(model, account => account.Name == "Foreign Account");
    }

    [Fact]
    public async Task Details_ForeignAccount_ReturnsNotFound()
    {
        var options = new DbContextOptionsBuilder<BankingDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        await using var dbContext = new BankingDbContext(options);

        var operatorUser = new AppUser
        {
            Email = "operator@test.local",
            FirstName = "Aster",
            LastName = "Bekele",
            PasswordHash = "hash"
        };

        var otherUser = new AppUser
        {
            Email = "other@test.local",
            FirstName = "Other",
            LastName = "User",
            PasswordHash = "hash"
        };

        var otherAccount = new BankAccount
        {
            UserId = otherUser.Id,
            Name = "Foreign Account",
            OfficialName = "Foreign Account",
            InstitutionName = "Other Bank",
            Mask = "0001",
            AccountType = AccountType.Depository,
            Subtype = "checking",
            CurrentBalance = 99999m,
            AvailableBalance = 99999m,
            Currency = "ETB",
            ShareableId = "OTHER-001"
        };

        dbContext.Users.AddRange(operatorUser, otherUser);
        dbContext.BankAccounts.Add(otherAccount);
        await dbContext.SaveChangesAsync();

        var controller = new BankAccountsController(dbContext);
        ControllerTestHelpers.SetAuthenticatedUser(controller, operatorUser.Id, operatorUser.Email, $"{operatorUser.FirstName} {operatorUser.LastName}");

        var result = await controller.Details(otherAccount.Id, CancellationToken.None);

        Assert.IsType<NotFoundResult>(result);
    }
}

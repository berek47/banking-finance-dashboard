using BankingSystem.Api.Controllers;
using BankingSystem.Api.Data;
using BankingSystem.Api.Models;
using BankingSystem.Api.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BankingSystem.Api.Tests;

public class ReportsPageControllerTests
{
    [Fact]
    public async Task Index_IncludesTransactionsAcrossEntireSelectedEndDate()
    {
        var options = new DbContextOptionsBuilder<BankingDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        await using var dbContext = new BankingDbContext(options);

        var user = new AppUser
        {
            Email = "reports@test.local",
            FirstName = "Rita",
            LastName = "Stone",
            PasswordHash = "hash"
        };

        var account = new BankAccount
        {
            UserId = user.Id,
            Name = "Operating Reserve",
            OfficialName = "Operating Reserve",
            InstitutionName = "Atlas Treasury",
            Mask = "4182",
            AccountType = AccountType.Depository,
            Subtype = "checking",
            CurrentBalance = 5000m,
            AvailableBalance = 4800m,
            Currency = "ETB",
            ShareableId = "OPS-001"
        };

        dbContext.Users.Add(user);
        dbContext.BankAccounts.Add(account);
        dbContext.Transactions.AddRange(
            new TransactionRecord
            {
                BankAccountId = account.Id,
                Name = "Payroll funding",
                Category = "Payroll",
                Channel = "ach",
                Amount = 600m,
                Direction = TransactionDirection.Debit,
                Source = TransactionSource.Transfer,
                OccurredAt = new DateTimeOffset(2026, 5, 4, 18, 45, 0, TimeSpan.Zero)
            },
            new TransactionRecord
            {
                BankAccountId = account.Id,
                Name = "Client settlement",
                Category = "Revenue",
                Channel = "wire",
                Amount = 1000m,
                Direction = TransactionDirection.Credit,
                Source = TransactionSource.Manual,
                OccurredAt = new DateTimeOffset(2026, 5, 2, 10, 30, 0, TimeSpan.Zero)
            },
            new TransactionRecord
            {
                BankAccountId = account.Id,
                Name = "Outside range",
                Category = "Revenue",
                Channel = "wire",
                Amount = 250m,
                Direction = TransactionDirection.Credit,
                Source = TransactionSource.Manual,
                OccurredAt = new DateTimeOffset(2026, 5, 5, 9, 0, 0, TimeSpan.Zero)
            });

        await dbContext.SaveChangesAsync();

        var controller = new ReportsPageController(dbContext);
        ControllerTestHelpers.SetAuthenticatedUser(controller, user.Id, user.Email, $"{user.FirstName} {user.LastName}");

        var result = await controller.Index(
            new DateTimeOffset(2026, 5, 1, 0, 0, 0, TimeSpan.Zero),
            new DateTimeOffset(2026, 5, 4, 0, 0, 0, TimeSpan.Zero),
            CancellationToken.None);

        var view = Assert.IsType<ViewResult>(result);
        var model = Assert.IsType<ReportsViewModel>(view.Model);

        Assert.Equal(1000m, model.TotalCredits);
        Assert.Equal(600m, model.TotalDebits);
        Assert.Equal(400m, model.NetCashFlow);
        Assert.Contains(model.CategoryBreakdown, item => item.Category == "Payroll" && item.Total == 600m);
        Assert.DoesNotContain(model.CategoryBreakdown, item => item.Total == 250m);
    }
}


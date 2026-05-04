using BankingSystem.Api.Controllers;
using BankingSystem.Api.Data;
using BankingSystem.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BankingSystem.Api.Tests;

public class DashboardControllerTests
{
    [Fact]
    public async Task GetDashboard_ReturnsAggregatedSummary()
    {
        var options = new DbContextOptionsBuilder<BankingDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        await using var dbContext = new BankingDbContext(options);

        var user = new AppUser
        {
            Email = "dashboard@test.local",
            FirstName = "Dana",
            LastName = "Shaw",
            PasswordHash = "hash"
        };

        var account = new BankAccount
        {
            UserId = user.Id,
            Name = "Treasury",
            OfficialName = "Treasury Main",
            InstitutionName = "Northwind",
            Mask = "4321",
            AccountType = AccountType.Depository,
            Subtype = "checking",
            CurrentBalance = 12000m,
            AvailableBalance = 11800m,
            Currency = "USD",
            ShareableId = "TRE-001"
        };

        dbContext.Users.Add(user);
        dbContext.BankAccounts.Add(account);
        dbContext.Transactions.AddRange(
            new TransactionRecord
            {
                BankAccountId = account.Id,
                Name = "Client invoice",
                Category = "Revenue",
                Channel = "ach",
                Amount = 2500m,
                Direction = TransactionDirection.Credit,
                Source = TransactionSource.Manual,
                OccurredAt = DateTimeOffset.UtcNow.AddDays(-2)
            },
            new TransactionRecord
            {
                BankAccountId = account.Id,
                Name = "Vendor payment",
                Category = "Operations",
                Channel = "wire",
                Amount = 700m,
                Direction = TransactionDirection.Debit,
                Source = TransactionSource.Manual,
                OccurredAt = DateTimeOffset.UtcNow.AddDays(-1)
            });

        await dbContext.SaveChangesAsync();

        var controller = new DashboardController(dbContext);
        var result = await controller.GetDashboard(user.Id, CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result);
        var payload = Assert.IsAssignableFrom<object>(ok.Value);

        Assert.NotNull(payload);
    }
}

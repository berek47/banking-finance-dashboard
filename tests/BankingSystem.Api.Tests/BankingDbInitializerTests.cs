using BankingSystem.Api.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;

namespace BankingSystem.Api.Tests;

public class BankingDbInitializerTests
{
    [Fact]
    public async Task InitializeAsync_SeedsDemoData_AndIsIdempotent()
    {
        var root = new InMemoryDatabaseRoot();
        var services = new ServiceCollection()
            .AddDbContext<BankingDbContext>(options =>
                options.UseInMemoryDatabase("initializer-tests", root))
            .BuildServiceProvider();

        await BankingDbInitializer.InitializeAsync(services);
        await BankingDbInitializer.InitializeAsync(services);

        await using var scope = services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<BankingDbContext>();

        Assert.Equal(2, await dbContext.Users.CountAsync());
        Assert.Equal(3, await dbContext.BankAccounts.CountAsync());
        Assert.Equal(1, await dbContext.Transfers.CountAsync());
        Assert.Equal(9, await dbContext.Transactions.CountAsync());
    }
}

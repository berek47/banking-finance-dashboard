using BankingSystem.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BankingSystem.Api.Data;

public static class BankingDbInitializer
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<BankingDbContext>();

        if (dbContext.Database.IsRelational())
        {
            await dbContext.Database.MigrateAsync();
        }
        else
        {
            await dbContext.Database.EnsureCreatedAsync();
        }

        if (await dbContext.Users.AnyAsync())
        {
            return;
        }

        var passwordHasher = new PasswordHasher<AppUser>();

        var userOne = new AppUser
        {
            Email = "admin@atlasbank.local",
            FirstName = "Aster",
            LastName = "Bekele"
        };

        var userTwo = new AppUser
        {
            Email = "analyst@atlasbank.local",
            FirstName = "Noah",
            LastName = "Carter"
        };

        userOne.PasswordHash = passwordHasher.HashPassword(userOne, "Password123!");
        userTwo.PasswordHash = passwordHasher.HashPassword(userTwo, "Password123!");

        var operationsAccount = new BankAccount
        {
            UserId = userOne.Id,
            Name = "Operations Reserve",
            OfficialName = "Atlas Operations Reserve",
            InstitutionName = "Atlas Treasury",
            Mask = "4182",
            AccountType = AccountType.Depository,
            Subtype = "checking",
            CurrentBalance = 26840.75m,
            AvailableBalance = 26200.75m,
            Currency = "USD",
            ShareableId = "ATLAS-OPS-01"
        };

        var payrollAccount = new BankAccount
        {
            UserId = userOne.Id,
            Name = "Payroll Float",
            OfficialName = "Atlas Payroll Float",
            InstitutionName = "Atlas Treasury",
            Mask = "9144",
            AccountType = AccountType.Depository,
            Subtype = "checking",
            CurrentBalance = 14220.10m,
            AvailableBalance = 14000.10m,
            Currency = "USD",
            ShareableId = "ATLAS-PAY-02"
        };

        var advisoryAccount = new BankAccount
        {
            UserId = userTwo.Id,
            Name = "Advisory Income",
            OfficialName = "Carter Advisory Income",
            InstitutionName = "Northwind Capital",
            Mask = "1028",
            AccountType = AccountType.Depository,
            Subtype = "business",
            CurrentBalance = 18670.45m,
            AvailableBalance = 18240.45m,
            Currency = "USD",
            ShareableId = "CARTER-ADV-03"
        };

        var transactions = new List<TransactionRecord>
        {
            new()
            {
                BankAccountId = operationsAccount.Id,
                Name = "Treasury cash sweep",
                Category = "Treasury",
                Channel = "internal",
                Amount = 5400.00m,
                Direction = TransactionDirection.Credit,
                Source = TransactionSource.Manual,
                Counterparty = "Head Office",
                OccurredAt = DateTimeOffset.UtcNow.AddDays(-8)
            },
            new()
            {
                BankAccountId = operationsAccount.Id,
                Name = "Cloud infrastructure",
                Category = "Operations",
                Channel = "card",
                Amount = 1180.25m,
                Direction = TransactionDirection.Debit,
                Source = TransactionSource.Manual,
                Counterparty = "Azure",
                OccurredAt = DateTimeOffset.UtcNow.AddDays(-6)
            },
            new()
            {
                BankAccountId = operationsAccount.Id,
                Name = "Regulatory filing fees",
                Category = "Compliance",
                Channel = "wire",
                Amount = 640.00m,
                Direction = TransactionDirection.Debit,
                Source = TransactionSource.Manual,
                Counterparty = "State Regulator",
                OccurredAt = DateTimeOffset.UtcNow.AddDays(-4)
            },
            new()
            {
                BankAccountId = payrollAccount.Id,
                Name = "Monthly payroll prefund",
                Category = "Payroll",
                Channel = "ach",
                Amount = 7200.00m,
                Direction = TransactionDirection.Credit,
                Source = TransactionSource.Manual,
                Counterparty = "Operating Reserve",
                OccurredAt = DateTimeOffset.UtcNow.AddDays(-10)
            },
            new()
            {
                BankAccountId = payrollAccount.Id,
                Name = "Benefits provider",
                Category = "Payroll",
                Channel = "ach",
                Amount = 980.40m,
                Direction = TransactionDirection.Debit,
                Source = TransactionSource.Manual,
                Counterparty = "Health Broker",
                OccurredAt = DateTimeOffset.UtcNow.AddDays(-5)
            },
            new()
            {
                BankAccountId = advisoryAccount.Id,
                Name = "Retainer income",
                Category = "Revenue",
                Channel = "ach",
                Amount = 8600.00m,
                Direction = TransactionDirection.Credit,
                Source = TransactionSource.Manual,
                Counterparty = "Enterprise Client",
                OccurredAt = DateTimeOffset.UtcNow.AddDays(-9)
            },
            new()
            {
                BankAccountId = advisoryAccount.Id,
                Name = "Reporting software",
                Category = "Technology",
                Channel = "card",
                Amount = 420.15m,
                Direction = TransactionDirection.Debit,
                Source = TransactionSource.Manual,
                Counterparty = "BI Suite",
                OccurredAt = DateTimeOffset.UtcNow.AddDays(-3)
            }
        };

        var transfer = new TransferRecord
        {
            SenderUserId = userOne.Id,
            ReceiverUserId = userTwo.Id,
            SourceAccountId = operationsAccount.Id,
            DestinationAccountId = advisoryAccount.Id,
            ReferenceCode = "TRX-ATLAS-0001",
            Amount = 1250.00m,
            Status = TransferStatus.Completed,
            Memo = "Analytics consulting retainer",
            CreatedAt = DateTimeOffset.UtcNow.AddDays(-2),
            CompletedAt = DateTimeOffset.UtcNow.AddDays(-2)
        };

        var transferTransactions = new List<TransactionRecord>
        {
            new()
            {
                BankAccountId = operationsAccount.Id,
                Transfer = transfer,
                Name = "Funds transfer sent",
                Category = "Transfer",
                Channel = "internal-transfer",
                Amount = 1250.00m,
                Direction = TransactionDirection.Debit,
                Source = TransactionSource.Transfer,
                Counterparty = advisoryAccount.Name,
                OccurredAt = DateTimeOffset.UtcNow.AddDays(-2)
            },
            new()
            {
                BankAccountId = advisoryAccount.Id,
                Transfer = transfer,
                Name = "Funds transfer received",
                Category = "Transfer",
                Channel = "internal-transfer",
                Amount = 1250.00m,
                Direction = TransactionDirection.Credit,
                Source = TransactionSource.Transfer,
                Counterparty = operationsAccount.Name,
                OccurredAt = DateTimeOffset.UtcNow.AddDays(-2)
            }
        };

        dbContext.Users.AddRange(userOne, userTwo);
        dbContext.BankAccounts.AddRange(operationsAccount, payrollAccount, advisoryAccount);
        dbContext.Transfers.Add(transfer);
        dbContext.Transactions.AddRange(transactions);
        dbContext.Transactions.AddRange(transferTransactions);

        await dbContext.SaveChangesAsync();
    }
}

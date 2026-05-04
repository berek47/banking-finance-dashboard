using BankingSystem.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace BankingSystem.Api.Data;

public class BankingDbContext(DbContextOptions<BankingDbContext> options) : DbContext(options)
{
    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<BankAccount> BankAccounts => Set<BankAccount>();
    public DbSet<TransactionRecord> Transactions => Set<TransactionRecord>();
    public DbSet<TransferRecord> Transfers => Set<TransferRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AppUser>(entity =>
        {
            entity.ToTable("Users");
            entity.HasKey(user => user.Id);
            entity.HasIndex(user => user.Email).IsUnique();
            entity.Property(user => user.Email).HasMaxLength(256);
            entity.Property(user => user.FirstName).HasMaxLength(100);
            entity.Property(user => user.LastName).HasMaxLength(100);
            entity.Property(user => user.PasswordHash).HasMaxLength(1000);
        });

        modelBuilder.Entity<BankAccount>(entity =>
        {
            entity.ToTable("BankAccounts");
            entity.HasKey(account => account.Id);
            entity.HasIndex(account => account.ShareableId).IsUnique();
            entity.Property(account => account.Name).HasMaxLength(120);
            entity.Property(account => account.OfficialName).HasMaxLength(160);
            entity.Property(account => account.InstitutionName).HasMaxLength(160);
            entity.Property(account => account.Mask).HasMaxLength(8);
            entity.Property(account => account.Subtype).HasMaxLength(80);
            entity.Property(account => account.Currency).HasMaxLength(3);
            entity.Property(account => account.CurrentBalance).HasPrecision(18, 2);
            entity.Property(account => account.AvailableBalance).HasPrecision(18, 2);
            entity.Property(account => account.AccountType).HasConversion<string>().HasMaxLength(40);
            entity.HasOne(account => account.User)
                .WithMany(user => user.BankAccounts)
                .HasForeignKey(account => account.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<TransactionRecord>(entity =>
        {
            entity.ToTable("Transactions");
            entity.HasKey(transaction => transaction.Id);
            entity.HasIndex(transaction => new { transaction.BankAccountId, transaction.OccurredAt });
            entity.Property(transaction => transaction.Name).HasMaxLength(160);
            entity.Property(transaction => transaction.Category).HasMaxLength(80);
            entity.Property(transaction => transaction.Channel).HasMaxLength(60);
            entity.Property(transaction => transaction.Counterparty).HasMaxLength(160);
            entity.Property(transaction => transaction.Amount).HasPrecision(18, 2);
            entity.Property(transaction => transaction.Direction).HasConversion<string>().HasMaxLength(20);
            entity.Property(transaction => transaction.Source).HasConversion<string>().HasMaxLength(40);
            entity.HasOne(transaction => transaction.BankAccount)
                .WithMany(account => account.Transactions)
                .HasForeignKey(transaction => transaction.BankAccountId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(transaction => transaction.Transfer)
                .WithMany(transfer => transfer.LedgerEntries)
                .HasForeignKey(transaction => transaction.TransferRecordId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<TransferRecord>(entity =>
        {
            entity.ToTable("Transfers");
            entity.HasKey(transfer => transfer.Id);
            entity.HasIndex(transfer => transfer.ReferenceCode).IsUnique();
            entity.Property(transfer => transfer.ReferenceCode).HasMaxLength(40);
            entity.Property(transfer => transfer.Status).HasConversion<string>().HasMaxLength(20);
            entity.Property(transfer => transfer.Amount).HasPrecision(18, 2);
            entity.Property(transfer => transfer.Memo).HasMaxLength(250);
            entity.HasOne(transfer => transfer.SenderUser)
                .WithMany(user => user.SentTransfers)
                .HasForeignKey(transfer => transfer.SenderUserId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(transfer => transfer.ReceiverUser)
                .WithMany(user => user.ReceivedTransfers)
                .HasForeignKey(transfer => transfer.ReceiverUserId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(transfer => transfer.SourceAccount)
                .WithMany(account => account.SentTransfers)
                .HasForeignKey(transfer => transfer.SourceAccountId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(transfer => transfer.DestinationAccount)
                .WithMany(account => account.ReceivedTransfers)
                .HasForeignKey(transfer => transfer.DestinationAccountId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}

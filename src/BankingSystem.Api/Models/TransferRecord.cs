using System.ComponentModel.DataAnnotations.Schema;

namespace BankingSystem.Api.Models;

public class TransferRecord
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid SenderUserId { get; set; }
    public Guid ReceiverUserId { get; set; }
    public Guid SourceAccountId { get; set; }
    public Guid DestinationAccountId { get; set; }
    public string ReferenceCode { get; set; } = $"TRX-{Guid.NewGuid():N}"[..16].ToUpperInvariant();
    public decimal Amount { get; set; }
    public TransferStatus Status { get; set; } = TransferStatus.Pending;
    public string? Memo { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? CompletedAt { get; set; }

    [InverseProperty(nameof(AppUser.SentTransfers))]
    public AppUser? SenderUser { get; set; }
    [InverseProperty(nameof(AppUser.ReceivedTransfers))]
    public AppUser? ReceiverUser { get; set; }
    [InverseProperty(nameof(BankAccount.SentTransfers))]
    public BankAccount? SourceAccount { get; set; }
    [InverseProperty(nameof(BankAccount.ReceivedTransfers))]
    public BankAccount? DestinationAccount { get; set; }
    public ICollection<TransactionRecord> LedgerEntries { get; set; } = [];
}

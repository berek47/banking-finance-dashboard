using System.ComponentModel.DataAnnotations.Schema;

namespace BankingSystem.Api.Models;

public class BankAccount
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string OfficialName { get; set; } = string.Empty;
    public string InstitutionName { get; set; } = string.Empty;
    public string Mask { get; set; } = string.Empty;
    public AccountType AccountType { get; set; }
    public string Subtype { get; set; } = string.Empty;
    public decimal CurrentBalance { get; set; }
    public decimal AvailableBalance { get; set; }
    public string Currency { get; set; } = "USD";
    public string ShareableId { get; set; } = Guid.NewGuid().ToString("N")[..12].ToUpperInvariant();
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public AppUser? User { get; set; }
    public ICollection<TransactionRecord> Transactions { get; set; } = [];
    [InverseProperty(nameof(TransferRecord.SourceAccount))]
    public ICollection<TransferRecord> SentTransfers { get; set; } = [];
    [InverseProperty(nameof(TransferRecord.DestinationAccount))]
    public ICollection<TransferRecord> ReceivedTransfers { get; set; } = [];
}

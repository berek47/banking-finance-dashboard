namespace BankingSystem.Api.Models;

public class TransactionRecord
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid BankAccountId { get; set; }
    public Guid? TransferRecordId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = "General";
    public string Channel { get; set; } = "online";
    public decimal Amount { get; set; }
    public TransactionDirection Direction { get; set; }
    public TransactionSource Source { get; set; } = TransactionSource.Manual;
    public bool IsPending { get; set; }
    public string? Counterparty { get; set; }
    public DateTimeOffset OccurredAt { get; set; } = DateTimeOffset.UtcNow;

    public BankAccount? BankAccount { get; set; }
    public TransferRecord? Transfer { get; set; }
}

using System.ComponentModel.DataAnnotations.Schema;

namespace BankingSystem.Api.Models;

public class AppUser
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Email { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public ICollection<BankAccount> BankAccounts { get; set; } = [];
    [InverseProperty(nameof(TransferRecord.SenderUser))]
    public ICollection<TransferRecord> SentTransfers { get; set; } = [];
    [InverseProperty(nameof(TransferRecord.ReceiverUser))]
    public ICollection<TransferRecord> ReceivedTransfers { get; set; } = [];
}

using System.ComponentModel.DataAnnotations;

namespace BankingSystem.Api.ViewModels;

public class TransferPageViewModel
{
    public CreateTransferPageModel Form { get; set; } = new();
    public List<AccountSelectorViewModel> SourceAccounts { get; set; } = [];
    public List<TransferRecipientViewModel> DestinationAccounts { get; set; } = [];
    public List<TransferListItemViewModel> RecentTransfers { get; set; } = [];
}

public class CreateTransferPageModel
{
    [Required]
    public Guid? SourceAccountId { get; set; }

    [Required]
    public Guid? DestinationAccountId { get; set; }

    [Required]
    [Range(typeof(decimal), "1", "999999999")]
    public decimal Amount { get; set; }

    [StringLength(250)]
    public string? Memo { get; set; }
}

public class TransferRecipientViewModel
{
    public Guid AccountId { get; set; }
    public Guid UserId { get; set; }
    public string Label { get; set; } = string.Empty;
}

public class TransferListItemViewModel
{
    public string ReferenceCode { get; set; } = string.Empty;
    public string SourceAccountName { get; set; } = string.Empty;
    public string DestinationAccountName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string? Memo { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}

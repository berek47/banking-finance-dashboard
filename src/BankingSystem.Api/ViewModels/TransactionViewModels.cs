namespace BankingSystem.Api.ViewModels;

public class TransactionsPageViewModel
{
    public Guid? SelectedAccountId { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public List<AccountSelectorViewModel> Accounts { get; set; } = [];
    public List<TransactionListItemViewModel> Transactions { get; set; } = [];
}

public class TransactionListItemViewModel
{
    public Guid Id { get; set; }
    public Guid BankAccountId { get; set; }
    public string AccountName { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Channel { get; set; } = string.Empty;
    public string Direction { get; set; } = string.Empty;
    public string Counterparty { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public bool IsPending { get; set; }
    public DateTimeOffset OccurredAt { get; set; }
}

public class AccountSelectorViewModel
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class AccountDetailsViewModel
{
    public AccountCardViewModel Account { get; set; } = new();
    public List<TransactionListItemViewModel> Transactions { get; set; } = [];
}

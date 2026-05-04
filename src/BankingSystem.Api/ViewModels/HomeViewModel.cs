namespace BankingSystem.Api.ViewModels;

public class HomeViewModel
{
    public string UserDisplayName { get; set; } = string.Empty;
    public int TotalBanks { get; set; }
    public decimal TotalCurrentBalance { get; set; }
    public decimal TotalAvailableBalance { get; set; }
    public List<AccountCardViewModel> Accounts { get; set; } = [];
    public List<TransactionListItemViewModel> RecentTransactions { get; set; } = [];
    public List<CategorySpendViewModel> SpendingByCategory { get; set; } = [];
}

public class AccountCardViewModel
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string InstitutionName { get; set; } = string.Empty;
    public string Mask { get; set; } = string.Empty;
    public string AccountType { get; set; } = string.Empty;
    public string Currency { get; set; } = "USD";
    public decimal CurrentBalance { get; set; }
    public decimal AvailableBalance { get; set; }
    public string ShareableId { get; set; } = string.Empty;
}

public class CategorySpendViewModel
{
    public string Category { get; set; } = string.Empty;
    public decimal Total { get; set; }
}

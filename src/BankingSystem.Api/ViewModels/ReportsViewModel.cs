namespace BankingSystem.Api.ViewModels;

public class ReportsViewModel
{
    public DateTimeOffset From { get; set; }
    public DateTimeOffset To { get; set; }
    public decimal TotalCredits { get; set; }
    public decimal TotalDebits { get; set; }
    public decimal NetCashFlow { get; set; }
    public List<CategorySpendViewModel> CategoryBreakdown { get; set; } = [];
}

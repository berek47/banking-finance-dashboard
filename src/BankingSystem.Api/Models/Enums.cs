namespace BankingSystem.Api.Models;

public enum AccountType
{
    Depository,
    Credit,
    Loan,
    Investment,
    Other
}

public enum TransactionDirection
{
    Debit,
    Credit
}

public enum TransactionSource
{
    Manual,
    Imported,
    Transfer
}

public enum TransferStatus
{
    Pending,
    Completed,
    Failed
}

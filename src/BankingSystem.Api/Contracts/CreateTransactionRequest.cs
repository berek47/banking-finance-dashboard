using BankingSystem.Api.Models;

namespace BankingSystem.Api.Contracts;

public record CreateTransactionRequest(
    Guid BankAccountId,
    string Name,
    string Category,
    string Channel,
    decimal Amount,
    TransactionDirection Direction,
    TransactionSource Source,
    bool IsPending,
    string? Counterparty,
    DateTimeOffset? OccurredAt);

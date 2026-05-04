namespace BankingSystem.Api.Contracts;

public record CreateTransferRequest(
    Guid SenderUserId,
    Guid ReceiverUserId,
    Guid SourceAccountId,
    Guid DestinationAccountId,
    decimal Amount,
    string? Memo);

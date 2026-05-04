using BankingSystem.Api.Models;

namespace BankingSystem.Api.Contracts;

public record CreateBankAccountRequest(
    Guid UserId,
    string Name,
    string OfficialName,
    string InstitutionName,
    string Mask,
    AccountType AccountType,
    string Subtype,
    decimal CurrentBalance,
    decimal AvailableBalance,
    string Currency);

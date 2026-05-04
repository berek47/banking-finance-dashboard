using System.Security.Claims;

namespace BankingSystem.Api.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static Guid GetUserId(this ClaimsPrincipal principal)
    {
        var rawValue = principal.FindFirstValue(ClaimTypes.NameIdentifier);

        return Guid.TryParse(rawValue, out var userId)
            ? userId
            : throw new InvalidOperationException("Authenticated user identifier is missing.");
    }
}

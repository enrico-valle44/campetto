using System.Security.Claims;

using Microsoft.IdentityModel.JsonWebTokens;

namespace Campetto.Api.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static Guid GetUserId(this ClaimsPrincipal principal) =>
    Guid.Parse(principal.FindFirstValue(JwtRegisteredClaimNames.Sub)!);
}

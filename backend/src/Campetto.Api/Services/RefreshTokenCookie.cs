namespace Campetto.Api.Services;

internal static class RefreshTokenCookie
{
    public const string Name = "campetto_refresh";
    public static void Set(HttpResponse response, IssuedRefreshToken token) =>
        response.Cookies.Append(Name, token.Value, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Path = "/api/auth",
            Expires = token.ExpiresAt
        });
}

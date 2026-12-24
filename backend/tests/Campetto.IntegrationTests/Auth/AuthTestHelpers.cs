using System.Net;
using System.Net.Http.Json;

using Campetto.Api.Contracts.Auth;
using Campetto.Infrastructure.Email;
using Campetto.IntegrationTests.Fixtures;

using Microsoft.AspNetCore.WebUtilities;

namespace Campetto.IntegrationTests.Auth;

internal static class AuthTestHelpers
{
    public static RegisterRequest NewRequest() => new(
        "Mario", "Rossi", $"{Guid.NewGuid():N}@example.com", "cavallo batteria corretto", true);

    public static async Task RegisterAndConfirmAsync(
        this CampettoApiFactory factory, HttpClient client, RegisterRequest request)
    {
        var registerResponse = await client.PostAsJsonAsync(
            "/api/auth/register", request, TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.Accepted, registerResponse.StatusCode);

        var email = Assert.Single(factory.Emails.SentTo(request.Email));

        var confirmResponse = await client.PostAsJsonAsync(
            "/api/auth/confirm-email", ReadConfirmationLink(email), TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.NoContent, confirmResponse.StatusCode);
    }

    public static ConfirmEmailRequest ReadConfirmationLink(EmailMessage email)
    {
        var line = email.TextBody.Split('\n').Single(l => l.StartsWith("https://", StringComparison.Ordinal));
        var query = QueryHelpers.ParseQuery(new Uri(line.Trim()).Query);

        return new ConfirmEmailRequest(Guid.Parse(query["userId"].ToString()), query["token"].ToString());
    }
}

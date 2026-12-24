using System.Net;
using System.Net.Http.Json;

using Campetto.Api.Contracts.Auth;
using Campetto.Domain.Entities;
using Campetto.IntegrationTests.Fixtures;

using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;

using static Campetto.IntegrationTests.Auth.AuthTestHelpers;

namespace Campetto.IntegrationTests.Auth;

public class RegistrationTests(CampettoApiFactory factory)
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Register_with_valid_data_sends_confirmation_email()
    {
        var request = NewRequest();

        var response = await _client.PostAsJsonAsync(
            "/api/auth/register", request, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Accepted, response.StatusCode);

        var email = Assert.Single(factory.Emails.SentTo(request.Email));
        Assert.Contains("https://campetto.test/confirm-email?userId=", email.TextBody);
    }

    [Fact]
    public async Task Register_with_short_password_returns_400()
    {
        var request = NewRequest() with { Password = "abc" };

        var response = await _client.PostAsJsonAsync(
            "/api/auth/register", request, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>(
            TestContext.Current.CancellationToken);
        var error = Assert.Single(problem!.Errors);
        Assert.Equal("Password", error.Key);

        Assert.Empty(factory.Emails.SentTo(request.Email));
    }

    [Fact]
    public async Task ConfirmEmail_with_tampered_token_returns_400()
    {
        var request = NewRequest();
        var registerResponse = await _client.PostAsJsonAsync(
             "/api/auth/register", request, TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.Accepted, registerResponse.StatusCode);

        var confirmRequest = ReadConfirmationLink(Assert.Single(factory.Emails.SentTo(request.Email)));
        var token = confirmRequest.Token;
        var tampered = confirmRequest with { Token = (token[0] == 'A' ? "B" : "A") + token[1..] };

        var confirmResponse = await _client.PostAsJsonAsync(
            "/api/auth/confirm-email", tampered, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.BadRequest, confirmResponse.StatusCode);

        var user = await FindUserAsync(request.Email);
        Assert.NotNull(user);
        Assert.False(user.EmailConfirmed);
    }

    [Fact]
    public async Task ConfirmEmail_with_valid_link_confirms_user()
    {
        var request = NewRequest();
        await factory.RegisterAndConfirmAsync(_client, request);

        var user = await FindUserAsync(request.Email);
        Assert.NotNull(user);
        Assert.True(user.EmailConfirmed);
    }

    [Fact]
    public async Task Register_with_confirmed_email_returns_202_and_sends_notice()
    {
        var request = NewRequest();
        await factory.RegisterAndConfirmAsync(_client, request);

        var response = await _client.PostAsJsonAsync(
            "/api/auth/register", request, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Accepted, response.StatusCode);

        var emails = factory.Emails.SentTo(request.Email);
        Assert.Equal(2, emails.Count);
        Assert.Equal("Hai già un account su campetto", emails[^1].Subject);

        var user = await FindUserAsync(request.Email);
        Assert.NotNull(user);
        Assert.True(user.EmailConfirmed);
    }

    [Fact]
    public async Task ResendConfirmation_for_unconfirmed_user_sends_new_email()
    {
        var request = NewRequest();
        var registerResponse = await _client.PostAsJsonAsync(
            "/api/auth/register", request, TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.Accepted, registerResponse.StatusCode);

        var resendResponse = await _client.PostAsJsonAsync(
            "/api/auth/resend-confirmation",
            new ResendConfirmationRequest(request.Email),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Accepted, resendResponse.StatusCode);

        var emails = factory.Emails.SentTo(request.Email);
        Assert.Equal(2, emails.Count);

        var confirmResponse = await _client.PostAsJsonAsync(
            "/api/auth/confirm-email", ReadConfirmationLink(emails[^1]), TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.NoContent, confirmResponse.StatusCode);

        var user = await FindUserAsync(request.Email);
        Assert.NotNull(user);
        Assert.True(user.EmailConfirmed);
    }

    private async Task<User?> FindUserAsync(string email)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();

        return await userManager.FindByEmailAsync(email);
    }

}

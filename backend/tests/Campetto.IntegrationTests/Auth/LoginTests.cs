using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

using Campetto.Api.Contracts.Auth;
using Campetto.Api.Contracts.Users;
using Campetto.IntegrationTests.Fixtures;

using Microsoft.AspNetCore.Mvc;

using static Campetto.IntegrationTests.Auth.AuthTestHelpers;

namespace Campetto.IntegrationTests.Auth;

public class LoginTests(CampettoApiFactory factory)
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Login_with_valid_credentials_returns_working_token()
    {
        var user = NewRequest();
        await factory.RegisterAndConfirmAsync(_client, user);

        var loginResponse = await LoginAsync(user.Email, user.Password);
        Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);

        var login = await loginResponse.Content.ReadFromJsonAsync<LoginResponse>(
            TestContext.Current.CancellationToken);
        Assert.NotNull(login);

        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", login.AccessToken);

        var meResponse = await _client.GetAsync("/api/users/me", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, meResponse.StatusCode);

        var me = await meResponse.Content.ReadFromJsonAsync<UserResponse>(TestContext.Current.CancellationToken);
        Assert.NotNull(me);
        Assert.Equal(user.Email, me.Email);
    }

    [Fact]
    public async Task GetMe_without_token_returns_401()
    {
        var response = await _client.GetAsync("/api/users/me", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Login_with_wrong_password_or_unknown_email_returns_same_error()
    {
        var user = NewRequest();
        await factory.RegisterAndConfirmAsync(_client, user);

        var wrongPassword = await LoginAsync(user.Email, "password sbagliata");
        var unknownEmail = await LoginAsync(NewRequest().Email, user.Password);

        Assert.Equal(HttpStatusCode.Unauthorized, wrongPassword.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unknownEmail.StatusCode);
        Assert.Equal(await ReadTitleAsync(wrongPassword), await ReadTitleAsync(unknownEmail));
    }

    [Fact]
    public async Task Login_with_unconfirmed_email_returns_401()
    {
        var user = NewRequest();
        var registerResponse = await _client.PostAsJsonAsync(
            "/api/auth/register", user, TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.Accepted, registerResponse.StatusCode);

        var response = await LoginAsync(user.Email, user.Password);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Login_after_five_failures_is_locked_even_with_right_password()
    {
        var user = NewRequest();
        await factory.RegisterAndConfirmAsync(_client, user);

        for (var attempt = 0; attempt < 5; attempt++)
            await LoginAsync(user.Email, "password sbagliata");

        var response = await LoginAsync(user.Email, user.Password);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    private Task<HttpResponseMessage> LoginAsync(string email, string password) =>
        _client.PostAsJsonAsync(
            "/api/auth/login", new LoginRequest(email, password), TestContext.Current.CancellationToken);

    private static async Task<string?> ReadTitleAsync(HttpResponseMessage response)
    {
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>(
            TestContext.Current.CancellationToken);

        return problem?.Title;
    }
}

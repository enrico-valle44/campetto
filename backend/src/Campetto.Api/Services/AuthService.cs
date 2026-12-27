using System.Text;

using Campetto.Api.Contracts.Auth;
using Campetto.Api.Options;
using Campetto.Domain.Entities;
using Campetto.Infrastructure.Email;

using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Options;

namespace Campetto.Api.Services;

public record AuthTokens(AccessToken AccessToken, IssuedRefreshToken RefreshToken);

public class AuthService(UserManager<User> userManager,
    IEmailService emailService,
    IOptions<FrontendOptions> frontendOptions,
    ILogger<AuthService> logger,
    AccessTokenService accessTokenService,
    RefreshTokenService refreshTokenService)
{
    public async Task RegisterAsync(RegisterRequest request, CancellationToken cancellationToken)
    {
        var existingUser = await userManager.FindByEmailAsync(request.Email);

        if (existingUser is { EmailConfirmed: true })
        {
            await SendAlreadyRegisteredEmailAsync(existingUser, cancellationToken);
            return;
        }

        if (existingUser is not null)
            await userManager.DeleteAsync(existingUser);

        var now = DateTimeOffset.UtcNow;

        var user = new User
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            UserName = request.Email,
            CreatedAt = now,
            AgeConfirmedAt = now,
        };

        var result = await userManager.CreateAsync(user, request.Password);

        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Code));
            throw new InvalidOperationException($"User creation failed: {errors}");
        }

        await SendConfirmationEmailAsync(user, cancellationToken);
    }

    public async Task<bool> ConfirmEmailAsync(ConfirmEmailRequest request)
    {
        var existingUser = await userManager.FindByIdAsync(request.UserId.ToString());

        if (existingUser is null)
            return false;

        string token;
        try
        {
            token = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(request.Token));
        }
        catch (FormatException)
        {
            return false;
        }

        var result = await userManager.ConfirmEmailAsync(existingUser, token);

        return result.Succeeded;
    }

    public async Task ResendConfirmationEmailAsync(ResendConfirmationRequest request, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByEmailAsync(request.Email);

        if (user is null || user.EmailConfirmed)
            return;

        await SendConfirmationEmailAsync(user, cancellationToken);
    }

    public async Task<AuthTokens?> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByEmailAsync(request.Email);
        if (user is null)
        {
            // Same work as a real check, so response time does not reveal who is registered.
            // The default hasher ignores the user argument.
            userManager.PasswordHasher.HashPassword(null!, request.Password);
            return null;
        }

        var isPasswordValid = await userManager.CheckPasswordAsync(user, request.Password);

        if (await userManager.IsLockedOutAsync(user))
            return null;

        if (!isPasswordValid)
        {
            await userManager.AccessFailedAsync(user);
            return null;
        }

        if (!user.EmailConfirmed)
            return null;

        await userManager.ResetAccessFailedCountAsync(user);
        var refreshToken = await refreshTokenService.StartSessionAsync(user.Id, cancellationToken);

        return new AuthTokens(accessTokenService.Create(user), refreshToken);
    }

    private async Task<string> CreateConfirmationLinkAsync(User user)
    {
        var token = await userManager.GenerateEmailConfirmationTokenAsync(user);
        var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));

        return $"{frontendOptions.Value.BaseUrl}/confirm-email?userId={user.Id}&token={encodedToken}";
    }

    private async Task SendAlreadyRegisteredEmailAsync(User user, CancellationToken cancellationToken)
    {
        var message = new EmailMessage(
            user.Email!,
            "Hai già un account su campetto",
            """
            Ciao,
            qualcuno ha provato a registrarsi su campetto con questo indirizzo, ma hai già un account.

            Se sei stato tu, accedi con la tua email e la tua password: non serve registrarsi di nuovo.
            Se non sei stato tu, ignora questa email: il tuo account non è cambiato.
            """);

        await TrySendEmailAsync(message, cancellationToken);
    }

    private async Task SendConfirmationEmailAsync(User user, CancellationToken cancellationToken)
    {
        var link = await CreateConfirmationLinkAsync(user);

        var message = new EmailMessage(
            user.Email!,
            "Conferma il tuo indirizzo email",
            $"""
            Ciao,
            per completare la registrazione a campetto apri questo link:

            {link}

            Il link vale 24 ore. Se non ti sei registrato tu, ignora questa email.
            """);

        await TrySendEmailAsync(message, cancellationToken);
    }

    private async Task TrySendEmailAsync(EmailMessage message, CancellationToken cancellationToken)
    {
        try
        {
            await emailService.SendAsync(message, cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "Could not send email: {Subject}", message.Subject);
        }
    }
}

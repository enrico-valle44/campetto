namespace Campetto.Infrastructure.Email;

public record EmailMessage(string To, string Subject, string TextBody);

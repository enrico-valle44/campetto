using System.Collections.Concurrent;

using Campetto.Infrastructure.Email;

namespace Campetto.IntegrationTests.Fixtures;

public class FakeEmailService : IEmailService
{
    private readonly ConcurrentQueue<EmailMessage> _messages = new();

    public Task SendAsync(EmailMessage message, CancellationToken cancellationToken)
    {
        _messages.Enqueue(message);
        return Task.CompletedTask;
    }

    public IReadOnlyList<EmailMessage> SentTo(string email) =>
        [.. _messages.Where(m => m.To == email)];
}

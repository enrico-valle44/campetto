using System.ComponentModel.DataAnnotations;

namespace Campetto.Api.Options;

public class RateLimitOptions
{
    [Range(1, 10_000)]
    public int AuthRequestsPerMinute { get; set; } = 10;
}

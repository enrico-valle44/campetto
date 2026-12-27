using System.ComponentModel.DataAnnotations;

namespace Campetto.Api.Options;

public class RefreshTokenOptions
{
    [Range(typeof(TimeSpan), "1.00:00:00", "365.00:00:00")]
    public TimeSpan TokenLifetime { get; set; }

    [Range(typeof(TimeSpan), "1.00:00:00", "365.00:00:00")]
    public TimeSpan SessionLifetime { get; set; }
}

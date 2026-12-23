using System.ComponentModel.DataAnnotations;

namespace Campetto.Api.Options;

public class JwtOptions
{

    [Required]
    public string Issuer { get; set; } = string.Empty;
    [Required]
    public string Audience { get; set; } = string.Empty;
    [Required, MinLength(32)]
    public string SigningKey { get; set; } = string.Empty;
    [Range(typeof(TimeSpan), "00:01:00", "01:00:00")]
    public TimeSpan AccessTokenLifetime { get; set; }
   
}

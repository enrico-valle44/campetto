
using System.ComponentModel.DataAnnotations;

namespace Campetto.Infrastructure.Email;

public class EmailOptions
{
    [Required]
    public string Host { get; set; } = string.Empty;
    [Required]
    public int Port { get; set; }
    public bool RequireTls { get; set; } = true;
    public string? Username { get; set; }
    public string? Password { get; set; }
    [Required, EmailAddress]
    public string FromAddress { get; set; } = string.Empty;
    [Required]
    public string FromName { get; set; } = string.Empty;
}

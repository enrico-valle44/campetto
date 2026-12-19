
using System.ComponentModel.DataAnnotations;

namespace Campetto.Api.Options;

public class FrontendOptions
{
    [Required, Url]
    public string BaseUrl { get; set; } = string.Empty;
}

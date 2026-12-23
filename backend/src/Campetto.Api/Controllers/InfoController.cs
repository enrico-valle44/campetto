using System.Reflection;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Campetto.Api.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/info")]
public sealed class InfoController : ControllerBase
{
    private const string AppName = "campetto";
    private static readonly string AppVersion =
        typeof(InfoController).Assembly
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?
            .InformationalVersion
        ?? "unknown";

    [HttpGet(Name = "GetAppInfo")]
    public ActionResult<AppInfoResponse> Get()
    {
        return Ok(new AppInfoResponse(Name: AppName, Version: AppVersion));
    }

}

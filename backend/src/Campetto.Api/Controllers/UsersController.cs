using Campetto.Api.Contracts.Users;
using Campetto.Api.Extensions;
using Campetto.Api.Services;

using Microsoft.AspNetCore.Mvc;

namespace Campetto.Api.Controllers;

[ApiController]
[Route("api/users")]
public class UsersController(UserService userService) : ControllerBase
{
    [HttpGet("me")]
    [ProducesResponseType<UserResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetMe()
    {
        var user = await userService.GetByIdAsync(User.GetUserId());
        if (user is null)
            return Unauthorized();

        return Ok(user);
    }
}

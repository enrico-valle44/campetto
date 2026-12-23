using Campetto.Api.Contracts.Users;
using Campetto.Domain.Entities;

using Microsoft.AspNetCore.Identity;

namespace Campetto.Api.Services;

public class UserService(UserManager<User> userManager)
{
    public async Task<UserResponse?> GetByIdAsync(Guid userId)
    {
        var user = await userManager.FindByIdAsync(userId.ToString());
        if (user is null)
            return null;

        return new UserResponse(user.Id, user.Email!, user.FirstName, user.LastName);
    }

}

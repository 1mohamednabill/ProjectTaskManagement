using Microsoft.AspNetCore.Identity;
using ProjectTaskManagement.Application.Abstractions.Identity;
using ProjectTaskManagement.Application.Common.Exceptions;
using ProjectTaskManagement.Application.Features.Auth.Dtos;
using ProjectTaskManagement.Domain.Constants;

namespace ProjectTaskManagement.Infrastructure.Identity;

public class IdentityService : IIdentityService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IJwtTokenService _jwt;

    public IdentityService(UserManager<ApplicationUser> userManager, IJwtTokenService jwt)
    {
        _userManager = userManager;
        _jwt = jwt;
    }

    public async Task<AuthResponse> RegisterAsync(string email, string userName, string password, CancellationToken cancellationToken = default)
    {
        var existing = await _userManager.FindByEmailAsync(email);
        if (existing is not null)
        {
            throw new AuthenticationException("A user with this email already exists.");
        }

        var user = new ApplicationUser
        {
            Email = email,
            UserName = userName,
            EmailConfirmed = true
        };

        var result = await _userManager.CreateAsync(user, password);
        if (!result.Succeeded)
        {
            var errors = string.Join("; ", result.Errors.Select(e => e.Description));
            throw new AuthenticationException($"Registration failed: {errors}");
        }

        await _userManager.AddToRoleAsync(user, Roles.User);

        return await BuildResponseAsync(user);
    }

    public async Task<AuthResponse> LoginAsync(string email, string password, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user is null)
        {
            throw new AuthenticationException("Invalid email or password.");
        }

        var valid = await _userManager.CheckPasswordAsync(user, password);
        if (!valid)
        {
            throw new AuthenticationException("Invalid email or password.");
        }

        return await BuildResponseAsync(user);
    }

    private async Task<AuthResponse> BuildResponseAsync(ApplicationUser user)
    {
        var roles = await _userManager.GetRolesAsync(user);
        var (token, expiresAt) = _jwt.GenerateToken(user.Id, user.Email!, roles);

        return new AuthResponse
        {
            UserId = user.Id,
            Email = user.Email!,
            UserName = user.UserName ?? string.Empty,
            Roles = roles.ToList(),
            AccessToken = token,
            ExpiresAt = expiresAt
        };
    }
}

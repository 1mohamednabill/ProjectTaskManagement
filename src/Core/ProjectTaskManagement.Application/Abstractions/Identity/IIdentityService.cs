using ProjectTaskManagement.Application.Features.Auth.Dtos;

namespace ProjectTaskManagement.Application.Abstractions.Identity;

public interface IIdentityService
{
    Task<AuthResponse> RegisterAsync(string email, string userName, string password, CancellationToken cancellationToken = default);
    Task<AuthResponse> LoginAsync(string email, string password, CancellationToken cancellationToken = default);
}

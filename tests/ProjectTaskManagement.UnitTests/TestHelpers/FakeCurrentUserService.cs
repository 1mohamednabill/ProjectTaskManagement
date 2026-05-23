using ProjectTaskManagement.Application.Abstractions.Identity;

namespace ProjectTaskManagement.UnitTests.TestHelpers;

public class FakeCurrentUserService : ICurrentUserService
{
    public FakeCurrentUserService(string? userId = "test-user-1", string? email = "test@user.com")
    {
        UserId = userId;
        Email = email;
    }

    public string? UserId { get; }
    public string? Email { get; }
    public bool IsAuthenticated => !string.IsNullOrEmpty(UserId);
    public bool IsInRole(string role) => false;
}

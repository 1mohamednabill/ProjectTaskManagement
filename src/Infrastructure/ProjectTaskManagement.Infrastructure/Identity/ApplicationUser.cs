using Microsoft.AspNetCore.Identity;

namespace ProjectTaskManagement.Infrastructure.Identity;

public class ApplicationUser : IdentityUser
{
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

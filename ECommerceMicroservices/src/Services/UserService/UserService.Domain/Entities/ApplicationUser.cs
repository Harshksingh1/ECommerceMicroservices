using Microsoft.AspNetCore.Identity;

namespace UserService.Domain.Entities;

public class ApplicationUser : IdentityUser<Guid>
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? ProfileImageUrl { get; set; }
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpiry { get; set; }
    public string? MfaOtp { get; set; }
    public DateTime? MfaOtpExpiry { get; set; }
    public bool IsMfaEnabled { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

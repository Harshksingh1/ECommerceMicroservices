using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using UserService.Application.DTOs;
using UserService.Application.Interfaces;
using UserService.Domain.Entities;
using UserService.Domain.Interfaces;

namespace UserService.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IConfiguration _config;
    private readonly IEmailService _emailService;

    public AuthService(UserManager<ApplicationUser> userManager, IConfiguration config, IEmailService emailService)
    {
        _userManager = userManager;
        _config = config;
        _emailService = emailService;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
    {
        var existing = await _userManager.FindByEmailAsync(dto.Email);
        if (existing != null) throw new Exception("Email already registered.");

        var user = new ApplicationUser
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            UserName = dto.Email,
            PhoneNumber = dto.PhoneNumber
        };

        var result = await _userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
            throw new Exception(string.Join(", ", result.Errors.Select(e => e.Description)));

        var role = dto.Role is "Admin" or "StoreManager" or "Customer" ? dto.Role : "Customer";
        await _userManager.AddToRoleAsync(user, role);

        return await GenerateTokensAsync(user);
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email)
            ?? throw new Exception("Invalid credentials.");

        if (!await _userManager.CheckPasswordAsync(user, dto.Password))
            throw new Exception("Invalid credentials.");

        if (user.IsMfaEnabled)
        {
            var otp = GenerateOtp();
            user.MfaOtp = otp;
            user.MfaOtpExpiry = DateTime.UtcNow.AddMinutes(5);
            await _userManager.UpdateAsync(user);
            await _emailService.SendOtpEmailAsync(user.Email!, otp);
            return new AuthResponseDto { RequiresMfa = true, Email = user.Email! };
        }

        return await GenerateTokensAsync(user);
    }

    public async Task<bool> VerifyMfaOtpAsync(VerifyOtpDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email)
            ?? throw new Exception("User not found.");

        if (user.MfaOtp != dto.Otp || user.MfaOtpExpiry < DateTime.UtcNow)
            return false;

        user.MfaOtp = null;
        user.MfaOtpExpiry = null;
        await _userManager.UpdateAsync(user);
        return true;
    }

    public async Task SendMfaOtpAsync(string email)
    {
        var user = await _userManager.FindByEmailAsync(email)
            ?? throw new Exception("User not found.");
        var otp = GenerateOtp();
        user.MfaOtp = otp;
        user.MfaOtpExpiry = DateTime.UtcNow.AddMinutes(5);
        await _userManager.UpdateAsync(user);
        await _emailService.SendOtpEmailAsync(email, otp);
    }

    public async Task<AuthResponseDto> RefreshTokenAsync(RefreshTokenDto dto)
    {
        var principal = GetPrincipalFromExpiredToken(dto.AccessToken);
        var email = principal.FindFirstValue(ClaimTypes.Email)
            ?? throw new Exception("Invalid token.");

        var user = await _userManager.FindByEmailAsync(email)
            ?? throw new Exception("User not found.");

        if (user.RefreshToken != dto.RefreshToken || user.RefreshTokenExpiry < DateTime.UtcNow)
            throw new Exception("Invalid or expired refresh token.");

        return await GenerateTokensAsync(user);
    }

    public async Task<UserProfileDto> GetProfileAsync(Guid userId)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString())
            ?? throw new Exception("User not found.");
        var roles = await _userManager.GetRolesAsync(user);
        return new UserProfileDto
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email!,
            PhoneNumber = user.PhoneNumber,
            ProfileImageUrl = user.ProfileImageUrl,
            IsMfaEnabled = user.IsMfaEnabled
        };
    }

    public async Task UpdateProfileAsync(Guid userId, UpdateProfileDto dto)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString())
            ?? throw new Exception("User not found.");
        user.FirstName = dto.FirstName;
        user.LastName = dto.LastName;
        user.PhoneNumber = dto.PhoneNumber;
        await _userManager.UpdateAsync(user);
    }

    public async Task<string> UploadProfileImageAsync(Guid userId, Stream imageStream, string fileName)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString())
            ?? throw new Exception("User not found.");

        var uploadsDir = Path.Combine("wwwroot", "uploads", "profiles");
        Directory.CreateDirectory(uploadsDir);
        var ext = Path.GetExtension(fileName);
        var savedName = $"{userId}{ext}";
        var filePath = Path.Combine(uploadsDir, savedName);

        using var fs = File.Create(filePath);
        await imageStream.CopyToAsync(fs);

        user.ProfileImageUrl = $"/uploads/profiles/{savedName}";
        await _userManager.UpdateAsync(user);
        return user.ProfileImageUrl;
    }

    private async Task<AuthResponseDto> GenerateTokensAsync(ApplicationUser user)
    {
        var roles = await _userManager.GetRolesAsync(user);
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Email, user.Email!),
            new(ClaimTypes.Name, $"{user.FirstName} {user.LastName}"),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };
        claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expiry = DateTime.UtcNow.AddHours(1);

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: expiry,
            signingCredentials: creds
        );

        var refreshToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);
        await _userManager.UpdateAsync(user);

        return new AuthResponseDto
        {
            AccessToken = new JwtSecurityTokenHandler().WriteToken(token),
            RefreshToken = refreshToken,
            Expiry = expiry,
            Email = user.Email!,
            Role = roles.FirstOrDefault() ?? "Customer"
        };
    }

    private ClaimsPrincipal GetPrincipalFromExpiredToken(string token)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var validation = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = key,
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = false
        };
        return new JwtSecurityTokenHandler().ValidateToken(token, validation, out _);
    }

    private static string GenerateOtp() =>
        Random.Shared.Next(100000, 999999).ToString();
}

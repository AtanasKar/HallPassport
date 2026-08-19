using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using HallPassport.Server.Models;

namespace HallPassport.Server.Services;

public record AuthUserDto(int Id, string Username, string FullName, string Role, string? Department);

public class AuthService
{
    readonly PasswordHasher<AppUser> _passwordHasher = new();
    readonly string _jwtKey;
    readonly string _jwtIssuer;
    readonly string _jwtAudience;

    public AuthService(IConfiguration configuration)
    {
        _jwtKey = configuration["Jwt:Key"] ?? "HallPassportDevSecretKey_ChangeInProduction!";
        _jwtIssuer = configuration["Jwt:Issuer"] ?? "HallPassport";
        _jwtAudience = configuration["Jwt:Audience"] ?? "HallPassport";
    }

    public string HashPassword(AppUser user, string password) =>
        _passwordHasher.HashPassword(user, password);

    public bool VerifyPassword(AppUser user, string password)
    {
        if (string.IsNullOrWhiteSpace(user.PasswordHash))
            return false;

        return _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password)
            != PasswordVerificationResult.Failed;
    }

    public string CreateToken(AppUser user)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.Username),
            new(ClaimTypes.GivenName, user.FullName),
            new(ClaimTypes.Role, user.Role.ToString()),
        };

        if (!string.IsNullOrWhiteSpace(user.Department))
            claims.Add(new Claim("department", user.Department));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer: _jwtIssuer,
            audience: _jwtAudience,
            claims: claims,
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public static AuthUserDto ToDto(AppUser user) =>
        new(user.Id, user.Username, user.FullName, user.Role.ToString(), user.Department);
}

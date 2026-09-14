using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BookingSystem.API.Entities;
using Microsoft.IdentityModel.Tokens;
using JwtRegisteredClaimNames = Microsoft.IdentityModel.JsonWebTokens.JwtRegisteredClaimNames;

namespace BookingSystem.API.Services;

public class TokenService
{
    private readonly IConfiguration _config;
    
    public TokenService(IConfiguration config) => _config = config;

    public async Task<string> CreateTokenAsync(ApplicationUser user)
    {
        var jwtConfig = _config.GetSection("Jwt");

        var key = new SymmetricSecurityKey
        (
            Encoding.UTF8.GetBytes(jwtConfig["Key"]!)
        );
        
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>()
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.UniqueName, user.UserName ?? ""),
            new Claim(JwtRegisteredClaimNames.Sub, user.PhoneNumber ?? ""),
        };

        var token = new JwtSecurityToken
        (
            issuer: jwtConfig["Issuer"],
            audience: jwtConfig["Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(
                double.Parse(jwtConfig["ExpiresMinutes"] ?? "60")
            ),
            signingCredentials: creds
        );
        
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
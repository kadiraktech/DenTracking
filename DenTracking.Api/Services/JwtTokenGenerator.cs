using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using DenTracking.Api.Options;
using DenTracking.Business.DTOs;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace DenTracking.Api.Services;

public class JwtTokenGenerator : IJwtTokenGenerator
{
    private readonly JwtOptions _jwtOptions;

    public JwtTokenGenerator(IOptions<JwtOptions> jwtOptions)
    {
        _jwtOptions = jwtOptions.Value;
    }

    public string GenerateToken(LoginResultDto loginResult)
    {
        if (loginResult.UserId is null || string.IsNullOrWhiteSpace(loginResult.Email))
        {
            throw new InvalidOperationException("Cannot create token for invalid login result.");
        }

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, loginResult.UserId.Value.ToString()),
            new(ClaimTypes.NameIdentifier, loginResult.UserId.Value.ToString()),
            new(ClaimTypes.Email, loginResult.Email),
            new(ClaimTypes.Name, loginResult.FullName ?? loginResult.Email),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString("N"))
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtOptions.Key));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expires = DateTime.UtcNow.AddMinutes(_jwtOptions.ExpiryMinutes);

        var token = new JwtSecurityToken(
            issuer: _jwtOptions.Issuer,
            audience: _jwtOptions.Audience,
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: expires,
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}

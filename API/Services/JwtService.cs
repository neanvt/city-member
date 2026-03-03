using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using API.Models;
using Microsoft.IdentityModel.Tokens;

namespace API.Services;

public interface IJwtService
{
    string GenerateToken(User user, IEnumerable<Organisation> organisations);
    string GenerateRefreshToken();
    ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
}

public class JwtService : IJwtService
{
    private readonly IConfiguration _configuration;

    public JwtService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public string GenerateToken(User user, IEnumerable<Organisation> organisations)
    {
        var jwtSettings = _configuration.GetSection("JwtSettings");
#pragma warning disable CS8604 // Possible null reference argument.
        var key = Encoding.ASCII.GetBytes(jwtSettings["Secret"]);
#pragma warning restore CS8604 // Possible null reference argument.
        var issuer = jwtSettings["Issuer"];
        var audience = jwtSettings["Audience"];
#pragma warning disable CS8604 // Possible null reference argument.
        var expiryMinutes = int.Parse(jwtSettings["ExpiryMinutes"]);
#pragma warning restore CS8604 // Possible null reference argument.

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.Username),
            new(ClaimTypes.Email, user.Email),
            new("MemberId", user.MemberId.ToString()),
            new("UserTypeId", user.UserTypeId.ToString()),
        };

        // Add organisation claims
        foreach (var org in organisations)
        {
            claims.Add(new Claim("OrganisationId", org.Id.ToString()));
            claims.Add(new Claim("OrganisationName", org.Name));
        }

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddMinutes(expiryMinutes),
            Issuer = issuer,
            Audience = audience,
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }

    public string GenerateRefreshToken()
    {
        return Guid.NewGuid().ToString();
    }

    public ClaimsPrincipal? GetPrincipalFromExpiredToken(string token)
    {
        var jwtSettings = _configuration.GetSection("JwtSettings");
#pragma warning disable CS8604 // Possible null reference argument.
        var key = Encoding.ASCII.GetBytes(jwtSettings["Secret"]);
#pragma warning restore CS8604 // Possible null reference argument.

        var tokenValidationParameters = new TokenValidationParameters
        {
            ValidateAudience = false,
            ValidateIssuer = false,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(key),
            ValidateLifetime = false
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out SecurityToken securityToken);

        if (securityToken is not JwtSecurityToken jwtSecurityToken ||
            !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
        {
            throw new SecurityTokenException("Invalid token");
        }

        return principal;
    }
}
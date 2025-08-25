using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace ChatCalcMvc.Services;

public class JwtOptions
{
    public string Secret { get; set; } = default!;
    public string Issuer { get; set; } = default!;
    public string Audience { get; set; } = default!;
    public int ExpiryMinutes { get; set; } = 120;
}

public interface ITokenService
{
    string CreateToken(int userId, string username);
    ClaimsPrincipal? ValidateToken(string token, bool validateLifetime = true);
}

public class TokenService : ITokenService
{
    private readonly JwtOptions _opts;
    private readonly byte[] _key;
    private readonly TokenValidationParameters _validationParams;

    public TokenService(IOptions<JwtOptions> options)
    {
        _opts = options.Value;
        _key = Encoding.UTF8.GetBytes(_opts.Secret);
        _validationParams = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidIssuer = _opts.Issuer,
            ValidAudience = _opts.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(_key),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(5)
        };
    }

    public string CreateToken(int userId, string username)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
            new Claim(ClaimTypes.Name, username)
        };
        var creds = new SigningCredentials(new SymmetricSecurityKey(_key), SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer: _opts.Issuer,
            audience: _opts.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_opts.ExpiryMinutes),
            signingCredentials: creds);
        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public ClaimsPrincipal? ValidateToken(string token, bool validateLifetime = true)
    {
        var handler = new JwtSecurityTokenHandler();
        try
        {
            var p = _validationParams.Clone();
            p.ValidateLifetime = validateLifetime;
            return handler.ValidateToken(token, p, out _);
        }
        catch { return null; }
    }
}

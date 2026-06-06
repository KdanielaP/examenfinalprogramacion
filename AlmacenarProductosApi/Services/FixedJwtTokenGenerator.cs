using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using AlmacenarProductosApi.Properties;

namespace AlmacenarProductosApi.Services;

public class FixedJwtTokenGenerator
{
    private readonly SwaggerAuthOptions _options;

    public FixedJwtTokenGenerator(IOptions<SwaggerAuthOptions> options)
    {
        _options = options.Value;
    }

    public string GetFixedToken()
    {
        // Si el token viene fijo ya listo en config, lo devolvemos.
        if (!string.IsNullOrWhiteSpace(_options.FixedToken) && !_options.FixedToken.Equals("change-me", StringComparison.OrdinalIgnoreCase))
        {
            return _options.FixedToken;
        }

        // En caso de no estar configurado, generamos un JWT firmado (para que Swagger/cliente pueda usarlo).
        // Nota: esto permite que la demo funcione inmediatamente, pero el usuario puede reemplazarlo.
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("dev-only-super-secret-key-please-change"));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: null,
            audience: null,
            claims: new[] { new Claim(ClaimTypes.Name, "fixed-user") },
            expires: DateTime.UtcNow.AddYears(10),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}


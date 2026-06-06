using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using AlmacenarProductosApi.Properties;

namespace AlmacenarProductosApi.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    [AllowAnonymous]
    [HttpGet("token")]
    public ActionResult<TokenResponse> GetToken([FromServices] IConfiguration configuration)
    {
        var jwtConfig = configuration.GetSection("Auth").Get<SwaggerAuthOptions>() ?? new SwaggerAuthOptions();

        var token = jwtConfig.FixedToken;
        if (string.IsNullOrWhiteSpace(token) || token.Equals("change-me", StringComparison.OrdinalIgnoreCase))
        {
            return Unauthorized("Fixed token no configurado. Edita appsettings.fixedtoken.json");
        }

        // El token fijo lo devolvemos tal cual (ya debe venir como string de JWT firmado).
        return new TokenResponse(token);
    }
}

public record TokenResponse(string Token);


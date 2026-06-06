using System.IdentityModel.Tokens.Jwt;
using System.Text;
using AlmacenarProductosApi.Controllers;
using AlmacenarProductosApi.Data;
using AlmacenarProductosApi.Properties;
using AlmacenarProductosApi.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<SwaggerAuthOptions>(builder.Configuration.GetSection("Auth"));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// Swagger + SecurityScheme
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "AlmacenarProductosApi", Version = "v1" });

    var scheme = new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Description = "Token fijo (JWT). Ingresa: Bearer {token}.",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    };

    c.AddSecurityDefinition("Bearer", scheme);
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        [scheme] = new System.Collections.Generic.List<string>()
    });
});

// MySQL
var connectionString = builder.Configuration.GetConnectionString("MySql")
                      ?? "Server=localhost;Port=3306;Database=almacenarproductos;User=root;Password=root;";

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// Fixed JWT token generator (server side)
builder.Services.AddSingleton<FixedJwtTokenGenerator>();

var jwtKeyBytes = Encoding.UTF8.GetBytes("dev-only-super-secret-key-please-change");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.RequireHttpsMetadata = false;
        options.SaveToken = true;

        // Validamos firma, y comparamos que el token sea el token fijo configurado.
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = false,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(jwtKeyBytes)
        };

        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = async ctx =>
            {
                var generator = ctx.HttpContext.RequestServices.GetRequiredService<FixedJwtTokenGenerator>();
                var fixedToken = generator.GetFixedToken();

                var authHeader = ctx.Request.Headers.Authorization.ToString();
                var expectedHeader = $"Bearer {fixedToken}";

                if (!authHeader.Equals(expectedHeader, StringComparison.Ordinal))
                {
                    ctx.Fail("Unauthorized token (fixed token required)");
                }
                await System.Threading.Tasks.Task.CompletedTask;
            }
        };
    });

builder.Services.AddAuthorization();

builder.Configuration.AddJsonFile("appsettings.fixedtoken.json", optional: true, reloadOnChange: true);

var app = builder.Build();

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "AlmacenarProductosApi v1");
});

app.MapGet("/", () => "AlmacenarProductosApi is running. See Swagger at /swagger.");

app.Run();


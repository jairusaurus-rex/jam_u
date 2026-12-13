using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using StudentRegistration.Api.Authentication;
using StudentRegistration.Api.DataBase;
using StudentRegistration.Api.UseCases;

using Microsoft.AspNetCore.Identity;
using StudentRegistration.Api.Models;



var builder = WebApplication.CreateBuilder(args);

var jwtOptions = builder.Configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>()
    ?? throw new InvalidOperationException("JWT configuration is missing.");
if (string.IsNullOrWhiteSpace(jwtOptions.Issuer) ||
    string.IsNullOrWhiteSpace(jwtOptions.Audience) ||
    Encoding.UTF8.GetByteCount(jwtOptions.SigningKey) < 32 ||
    jwtOptions.ExpirationMinutes <= 0)
{
    throw new InvalidOperationException(
        "Configure Jwt:Issuer, Jwt:Audience, Jwt:ExpirationMinutes, and a Jwt:SigningKey of at least 32 UTF-8 bytes.");
}

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDatabaseServices(builder.Configuration);
builder.Services.AddUseCases();
builder.Services.Configure<JwtOptions>(
    builder.Configuration.GetSection(JwtOptions.SectionName));
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtOptions.SigningKey)),
            ValidateIssuer = true,
            ValidIssuer = jwtOptions.Issuer,
            ValidateAudience = true,
            ValidAudience = jwtOptions.Audience,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(30),
            NameClaimType = ClaimTypes.Name,
            RoleClaimType = ClaimTypes.Role
        };
    });
builder.Services.AddAuthorization();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
/*
if (app.Environment.IsDevelopment())
{
    var hasher = new PasswordHasher<User>();
    var users = new[]
    {
        new User { Id = 1, Email = "alicej@jamu.edu" },
        new User { Id = 2, Email = "bobs@jamu.edu" },
        new User { Id = 3, Email = "charlieb@jamu.edu" },
        new User { Id = 4, Email = "dianaj@jamu.edu" },
        new User { Id = 5, Email = "adminu@jamu.edu" }
    };

    foreach (var user in users)
    {
        Console.WriteLine($"{user.Email}\t{hasher.HashPassword(user, "example")}");
    }
}
*/

app.Run();

using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using StudentRegistration.Api.Authentication;
using StudentRegistration.Api.DbAccess.Interfaces;
using StudentRegistration.Api.DTOs;
using StudentRegistration.Api.Models;
using StudentRegistration.Api.UseCases.Interfaces;

namespace StudentRegistration.Api.UseCases;

public sealed class LoginUseCase : ILoginUseCase
{
    private readonly IUserDbAccess _users;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly JwtOptions _jwtOptions;
    private readonly ILogger<LoginUseCase> _logger;

    public LoginUseCase(
        IUserDbAccess users,
        IPasswordHasher<User> passwordHasher,
        IOptions<JwtOptions> jwtOptions,
        ILogger<LoginUseCase> logger)
    {
        _users = users;
        _passwordHasher = passwordHasher;
        _jwtOptions = jwtOptions.Value;
        _logger = logger;
    }

    public async Task<LoginResponseDto?> ExecuteAsync(
        LoginRequestDto request,
        CancellationToken cancellationToken)
    {
        try
        {
            var user = await _users.GetByEmailAsync(request.Email.Trim(), cancellationToken);
            if (user is null)
            {
                return null;
            }

            if (string.IsNullOrWhiteSpace(user.PasswordHash))
            {
                _logger.LogWarning(
                    "Stored password hash for user {UserId} is empty.",
                    user.Id);
                return null;
            }

            PasswordVerificationResult verificationResult;
            try
            {
                verificationResult = _passwordHasher.VerifyHashedPassword(
                    user,
                    user.PasswordHash,
                    request.Password);
            }
            catch (FormatException exception)
            {
                _logger.LogWarning(
                    exception,
                    "Stored password hash for user {UserId} is malformed.",
                    user.Id);
                return null;
            }

            if (verificationResult == PasswordVerificationResult.Failed)
            {
                return null;
            }

            var now = DateTime.UtcNow;
            var expiresAt = now.AddMinutes(_jwtOptions.ExpirationMinutes);
            var role = user.IsAdmin ? "Admin" : "Student";
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Email),
                new Claim(ClaimTypes.Role, role)
            };
            var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtOptions.SigningKey));
            var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(
                issuer: _jwtOptions.Issuer,
                audience: _jwtOptions.Audience,
                claims: claims,
                notBefore: now,
                expires: expiresAt,
                signingCredentials: credentials);

            return new LoginResponseDto
            {
                AccessToken = new JwtSecurityTokenHandler().WriteToken(token),
                ExpiresAtUtc = expiresAt,
                UserId = user.Id,
                Email = user.Email,
                Role = role
            };
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Failed to execute login.");
            throw;
        }
    }
}

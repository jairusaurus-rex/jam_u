using StudentRegistration.Api.DbAccess.Interfaces;
using StudentRegistration.Api.DTOs;
using StudentRegistration.Api.Enums;
using StudentRegistration.Api.UseCases.Interfaces;

namespace StudentRegistration.Api.UseCases;

public sealed class GetUserInfoByUserId : IGetUserInfoByUserId
{
    private readonly IUserDbAccess _userDbAccess;
    private readonly ILogger<GetUserInfoByUserId> _logger;

    public GetUserInfoByUserId(
        IUserDbAccess userDbAccess,
        ILogger<GetUserInfoByUserId> logger)
    {
        _userDbAccess = userDbAccess;
        _logger = logger;
    }

    public async Task<UserDto> GetUserInfoByUserIdAsync(int userId)
    {
        try
        {
            var user = await _userDbAccess.GetUserByUserIdAsync(userId);

            return user ?? throw new InvalidOperationException($"User with ID {userId} was not found.");
        }
        catch (Exception exception)
        {
            _logger.LogError(
                exception,
                "Failed to get courses for user {UserId}.",
                userId);
            throw;
        }
    }
}

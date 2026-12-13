using StudentRegistration.Api.DTOs;

namespace StudentRegistration.Api.UseCases.Interfaces;

public interface IGetUserInfoByUserId
{
    Task<UserDto> GetUserInfoByUserIdAsync(int userId);
}

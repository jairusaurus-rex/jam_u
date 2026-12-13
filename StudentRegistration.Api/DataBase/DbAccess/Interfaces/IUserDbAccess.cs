using StudentRegistration.Api.DTOs;
using StudentRegistration.Api.Models;

namespace StudentRegistration.Api.DbAccess.Interfaces;

public interface IUserDbAccess
{

    Task<User?> GetByEmailAsync(string email);
    Task<UserDto?> GetUserByUserIdAsync(int userId);
}

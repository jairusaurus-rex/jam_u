using StudentRegistration.Api.Models;
using StudentRegistration.Api.DTOs;

namespace StudentRegistration.Api.DbAccess.Interfaces;

public interface IUserDbAccess
{
    Task<IReadOnlyList<UserDto>> GetAllAsync(CancellationToken cancellationToken);

    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken);
}

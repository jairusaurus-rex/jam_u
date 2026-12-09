using StudentRegistration.Api.DTOs;

namespace StudentRegistration.Api.DbAccess.Interfaces;

public interface IUserDbAccess
{
    Task<IReadOnlyList<UserDto>> GetAllAsync(CancellationToken cancellationToken);
}

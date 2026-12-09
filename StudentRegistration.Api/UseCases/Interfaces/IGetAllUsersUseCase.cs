using StudentRegistration.Api.DTOs;

namespace StudentRegistration.Api.UseCases.Interfaces;

public interface IGetAllUsersUseCase
{
    Task<IReadOnlyList<UserDto>> ExecuteAsync(CancellationToken cancellationToken);
}

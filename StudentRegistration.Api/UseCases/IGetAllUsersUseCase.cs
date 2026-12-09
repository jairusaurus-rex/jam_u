using StudentRegistration.Api.DTOs;

namespace StudentRegistration.Api.UseCases;

public interface IGetAllUsersUseCase
{
    Task<IReadOnlyList<UserResponse>> ExecuteAsync(CancellationToken cancellationToken);
}

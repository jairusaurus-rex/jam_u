using StudentRegistration.Api.DTOs;

namespace StudentRegistration.Api.UseCases.Interfaces;

public interface IGetAllUsersUseCase
{
    Task<IReadOnlyList<UserResponse>> ExecuteAsync(CancellationToken cancellationToken);
}

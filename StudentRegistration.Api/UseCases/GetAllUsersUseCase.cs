using StudentRegistration.Api.DbAccess.Interfaces;
using StudentRegistration.Api.DTOs;
using StudentRegistration.Api.UseCases.Interfaces;

namespace StudentRegistration.Api.UseCases;

public sealed class GetAllUsersUseCase : IGetAllUsersUseCase
{
    private readonly IUserDbAccess _users;

    public GetAllUsersUseCase(IUserDbAccess users)
    {
        _users = users;
    }

    public Task<IReadOnlyList<UserDto>> ExecuteAsync(
        CancellationToken cancellationToken)
    {
        return _users.GetAllAsync(cancellationToken);
    }
}

using StudentRegistration.Api.DbAccess;
using StudentRegistration.Api.DTOs;

namespace StudentRegistration.Api.UseCases;

public sealed class GetAllUsersUseCase : IGetAllUsersUseCase
{
    private readonly IUserDbAccess _users;

    public GetAllUsersUseCase(IUserDbAccess users)
    {
        _users = users;
    }

    public async Task<IReadOnlyList<UserResponse>> ExecuteAsync(
        CancellationToken cancellationToken)
    {
        var users = await _users.GetAllAsync(cancellationToken);
        return users
            .Select(user => new UserResponse(
                user.Id,
                user.FirstName,
                user.LastName,
                user.Email))
            .ToArray();
    }
}

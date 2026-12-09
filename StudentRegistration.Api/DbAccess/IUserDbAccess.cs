namespace StudentRegistration.Api.DbAccess;

public interface IUserDbAccess
{
    Task<IReadOnlyList<UserRecord>> GetAllAsync(CancellationToken cancellationToken);
}

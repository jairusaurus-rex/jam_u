namespace StudentRegistration.Api.DbAccess.Interfaces;

public interface IUserDbAccess
{
    Task<IReadOnlyList<UserRecord>> GetAllAsync(CancellationToken cancellationToken);
}

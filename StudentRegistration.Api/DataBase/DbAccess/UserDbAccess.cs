using Microsoft.EntityFrameworkCore;
using StudentRegistration.Api.Data;
using StudentRegistration.Api.DbAccess.Interfaces;

namespace StudentRegistration.Api.DbAccess;

public sealed class UserDbAccess : IUserDbAccess
{
    private readonly StudentRegistrationDbContext _dbContext;

    public UserDbAccess(StudentRegistrationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<UserRecord>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await _dbContext.Users
            .AsNoTracking()
            .OrderBy(user => user.Id)
            .Select(user => new UserRecord(
                user.Id,
                user.FirstName,
                user.LastName,
                user.Email))
            .ToListAsync(cancellationToken);
    }
}

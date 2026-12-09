using Microsoft.EntityFrameworkCore;
using StudentRegistration.Api.Models;
using StudentRegistration.Api.Persistence;

namespace StudentRegistration.Api.DbAccess;

public sealed class StudentRepository : IStudentRepository
{
    private readonly StudentRegistrationDbContext _dbContext;

    public StudentRepository(StudentRegistrationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Student> AddAsync(Student student, CancellationToken cancellationToken)
    {
        _dbContext.Students.Add(student);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return student;
    }

    public Task<Student?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return _dbContext.Students
            .SingleOrDefaultAsync(student => student.Id == id, cancellationToken);
    }
}

using StudentRegistration.Api.Models;

namespace StudentRegistration.Api.DbAccess;

public interface IStudentRepository
{
    Task<Student> AddAsync(Student student, CancellationToken cancellationToken);
    Task<Student?> GetByIdAsync(int id, CancellationToken cancellationToken);
}

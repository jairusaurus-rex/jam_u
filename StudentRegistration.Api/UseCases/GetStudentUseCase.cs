using StudentRegistration.Api.DbAccess;
using StudentRegistration.Api.DTOs;

namespace StudentRegistration.Api.UseCases;

public sealed class GetStudentUseCase
{
    private readonly IStudentRepository _students;

    public GetStudentUseCase(IStudentRepository students)
    {
        _students = students;
    }

    public async Task<StudentResponse?> ExecuteAsync(int id, CancellationToken cancellationToken)
    {
        var student = await _students.GetByIdAsync(id, cancellationToken);
        return student is null
            ? null
            : new StudentResponse(
                student.Id,
                student.FirstName,
                student.LastName,
                student.Email,
                student.RegisteredAtUtc);
    }
}

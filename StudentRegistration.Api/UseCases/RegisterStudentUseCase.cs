using StudentRegistration.Api.DbAccess;
using StudentRegistration.Api.DTOs;
using StudentRegistration.Api.Models;

namespace StudentRegistration.Api.UseCases;

public sealed class RegisterStudentUseCase
{
    private readonly IStudentRepository _students;

    public RegisterStudentUseCase(IStudentRepository students)
    {
        _students = students;
    }

    public async Task<StudentResponse> ExecuteAsync(
        RegisterStudentRequest request,
        CancellationToken cancellationToken)
    {
        var student = await _students.AddAsync(
            new Student
            {
                FirstName = request.FirstName.Trim(),
                LastName = request.LastName.Trim(),
                Email = request.Email.Trim(),
                RegisteredAtUtc = DateTime.UtcNow
            },
            cancellationToken);

        return new StudentResponse(
            student.Id,
            student.FirstName,
            student.LastName,
            student.Email,
            student.RegisteredAtUtc);
    }
}

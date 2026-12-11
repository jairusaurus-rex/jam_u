using StudentRegistration.Api.DbAccess.Interfaces;
using StudentRegistration.Api.DTOs;
using StudentRegistration.Api.UseCases.Interfaces;

namespace StudentRegistration.Api.UseCases;

public sealed class SetStudentCourseRequestUseCase : ISetStudentCourseRequestUseCase
{
    private readonly IUserDbAccess _users;

    public SetStudentCourseRequestUseCase(IUserDbAccess users)
    {
        
    }

    public Task<bool> SetStudentCourseRequestAsync(int studentId, int courseId)
    {
        return Task.FromResult(true);
    }
    
}

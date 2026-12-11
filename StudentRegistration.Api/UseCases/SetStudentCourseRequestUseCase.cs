using StudentRegistration.Api.DbAccess.Interfaces;
using StudentRegistration.Api.UseCases.Interfaces;

namespace StudentRegistration.Api.UseCases;

public sealed class SetStudentCourseRequestUseCase : ISetStudentCourseRequestUseCase
{
    private readonly IUserDbAccess _users;

    public SetStudentCourseRequestUseCase()
    {
        
    }

    public Task<bool> SetStudentCourseRequestAsync(int studentId, int courseId)
    {
        return Task.FromResult(true);
    }
    
}

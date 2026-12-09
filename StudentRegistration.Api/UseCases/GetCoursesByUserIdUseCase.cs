using StudentRegistration.Api.DbAccess.Interfaces;
using StudentRegistration.Api.DTOs;
using StudentRegistration.Api.UseCases.Interfaces;

namespace StudentRegistration.Api.UseCases;

public sealed class GetCoursesByUserIdUseCase : IGetCoursesByUserIdUseCase
{
    private readonly ICourseDbAccess _courses;

    public GetCoursesByUserIdUseCase(ICourseDbAccess courses)
    {
        _courses = courses;
    }

    public Task<IEnumerable<CourseListDto>> GetCoursesByUserIdAsync(int userId)
    {
        return _courses.GetByUserIdAsync(userId);
    }

}

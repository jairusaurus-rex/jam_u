using StudentRegistration.Api.DTOs;

namespace StudentRegistration.Api.UseCases.Interfaces;

public interface IGetCoursesByUserIdUseCase
{
    Task<IEnumerable<CourseListDto>> GetCoursesByUserIdAsync(int userId);
}

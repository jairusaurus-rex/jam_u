
using StudentRegistration.Api.DTOs;

namespace StudentRegistration.Api.UseCases.Interfaces;

public interface IGetRequestedCoursesUseCase
{
    Task<IEnumerable<RequestCourseListDto>> GetRequestedCoursesAsync();
}



using StudentRegistration.Api.DbAccess.Interfaces;
using StudentRegistration.Api.DTOs;
using StudentRegistration.Api.Enums;
using StudentRegistration.Api.UseCases.Interfaces;

namespace StudentRegistration.Api.UseCases;

public sealed class GetRequestedCoursesUseCase : IGetRequestedCoursesUseCase
{
    private readonly IStudentCourseDbAccess _studentCourses;
    private readonly ILogger<GetRequestedCoursesUseCase> _logger;

    public GetRequestedCoursesUseCase(
        IStudentCourseDbAccess studentCourses,
        ILogger<GetRequestedCoursesUseCase> logger)
    {
        _studentCourses = studentCourses;
        _logger = logger;
    }

    public async Task<IEnumerable<RequestCourseListDto>> GetRequestedCoursesAsync()
    {
        try
        {
            List<RequestCourseListDto> requests = (await _studentCourses.GetRequestCourseListByUserIdAsync()).ToList();

            
            foreach (var request in requests)
            {
                
                List<string> passedCourseNumbers = request.StudentCourseHistory.Where(course => course.StatusId == (int)RegistrationStatusCodeENUM.Passed).Select(course => course.CourseNumber).ToList();

                foreach (var prerequisite in request.Prerequisites)
                {
                    if (passedCourseNumbers.Contains(prerequisite.CourseNumber))
                    {
                        prerequisite.IsPassed = true;
                    }
                }
            }

            return await Task.FromResult(requests);
        }
        catch (Exception exception)
        {
            _logger.LogError(
                exception,
                "Failed to get requested courses");
            throw;
        }
    }
}

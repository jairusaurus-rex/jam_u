using StudentRegistration.Api.DbAccess.Interfaces;
using StudentRegistration.Api.DTOs;
using StudentRegistration.Api.Enums;
using StudentRegistration.Api.UseCases.Interfaces;

namespace StudentRegistration.Api.UseCases;

public sealed class GetCoursesByUserIdUseCase : IGetCoursesByUserIdUseCase
{
    private readonly ICourseOfferingDbAccess _courses;
    private readonly ILogger<GetCoursesByUserIdUseCase> _logger;

    public GetCoursesByUserIdUseCase(
        ICourseOfferingDbAccess courses,
        ILogger<GetCoursesByUserIdUseCase> logger)
    {
        _courses = courses;
        _logger = logger;
    }

    public async Task<IEnumerable<CourseListDto>> GetCoursesByUserIdAsync(int userId)
    {
        try
        {
            List<CourseListDto> courses = (await _courses.GetListByUserIdAsync(userId)).ToList();

            List<string> passedCourseNumbers = courses.Where(course => course.StatusId == (int)RegistrationStatusCodeENUM.Passed).Select(course => course.CourseNumber).ToList();
            List<string> rejectedCourseNumbers = courses.Where(course => course.StatusId == (int)RegistrationStatusCodeENUM.Rejected).Select(course => course.CourseNumber).ToList();
            List<string> acceptedCourseNumbers = courses.Where(course => course.StatusId == (int)RegistrationStatusCodeENUM.Accepted).Select(course => course.CourseNumber).ToList();
            List<string> requestedCourseNumbers = courses.Where(course => course.StatusId == (int)RegistrationStatusCodeENUM.Requested).Select(course => course.CourseNumber).ToList();

            foreach (var course in courses)
            {
                if (passedCourseNumbers.Contains(course.CourseNumber) && course.StatusId != (int)RegistrationStatusCodeENUM.Passed)
                {
                    course.Status = "Already Passed";
                }
                if(rejectedCourseNumbers.Contains(course.CourseNumber) && course.StatusId != (int)RegistrationStatusCodeENUM.Rejected)
                {
                    course.Status = "Already Rejected";
                }
                if(acceptedCourseNumbers.Contains(course.CourseNumber) && course.StatusId != (int)RegistrationStatusCodeENUM.Accepted)
                {
                    course.Status = "Already Accepted";
                }
                if(requestedCourseNumbers.Contains(course.CourseNumber) && course.StatusId != (int)RegistrationStatusCodeENUM.Requested)
                {
                    course.Status = "Already Requested";
                }

                foreach (var prerequisite in course.Prerequisites)
                {
                    if (passedCourseNumbers.Contains(prerequisite.CourseNumber))
                    {
                        prerequisite.IsPassed = true;
                    }
                }
            }

            return await Task.FromResult(courses);
        }
        catch (Exception exception)
        {
            _logger.LogError(
                exception,
                "Failed to get courses for user {UserId}.",
                userId);
            throw;
        }
    }
}

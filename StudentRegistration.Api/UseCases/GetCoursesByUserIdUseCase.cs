using Microsoft.Extensions.Logging;
using StudentRegistration.Api.DbAccess.Interfaces;
using StudentRegistration.Api.DTOs;
using StudentRegistration.Api.UseCases.Interfaces;

namespace StudentRegistration.Api.UseCases;

public sealed class GetCoursesByUserIdUseCase : IGetCoursesByUserIdUseCase
{
    private readonly ICourseDbAccess _courses;
    private readonly ILogger<GetCoursesByUserIdUseCase> _logger;

    public GetCoursesByUserIdUseCase(
        ICourseDbAccess courses,
        ILogger<GetCoursesByUserIdUseCase> logger)
    {
        _courses = courses;
        _logger = logger;
    }

    public async Task<IEnumerable<CourseListDto>> GetCoursesByUserIdAsync(int userId)
    {
        try
        {
            return await _courses.GetByUserIdAsync(userId);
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

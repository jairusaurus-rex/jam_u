using StudentRegistration.Api.DbAccess.Interfaces;
using StudentRegistration.Api.Enums;
using StudentRegistration.Api.Models;
using StudentRegistration.Api.DTOs;
using StudentRegistration.Api.UseCases.Interfaces;
using Microsoft.Extensions.Logging;

namespace StudentRegistration.Api.UseCases;

public sealed class SetStudentCourseDropUseCase : ISetStudentCourseDropUseCase
{
    private readonly IStudentCourseDbAccess _studentCourseDbAccess;
    private readonly ICourseDbAccess _courseDbAccess;
    private readonly ICourseOfferingDbAccess _courseOfferingDbAccess;
    private readonly ILogger<SetStudentCourseDropUseCase> _logger;

    public SetStudentCourseDropUseCase(
        IStudentCourseDbAccess studentCourseDbAccess,
        ICourseDbAccess courseDbAccess,
        ICourseOfferingDbAccess courseOfferingDbAccess,
        ILogger<SetStudentCourseDropUseCase> logger)
    {
        _studentCourseDbAccess = studentCourseDbAccess;
        _courseDbAccess = courseDbAccess;
        _courseOfferingDbAccess = courseOfferingDbAccess;
        _logger = logger;
    }

    public async Task<StudentCourseRequestResultDto> SetStudentCourseDropAsync(int studentId, int courseOfferingId)
    {
        try
        {
            var droppableStatusIds = new List<int>
            {
                (int)RegistrationStatusCodeENUM.Requested,
                (int)RegistrationStatusCodeENUM.Accepted,
                (int)RegistrationStatusCodeENUM.Rejected
            };
            var studentCourse = await _studentCourseDbAccess.GetStudentCourseByOfferingIdAsync(courseOfferingId, studentId);

            if (studentCourse == null || !droppableStatusIds.Contains(studentCourse.StatusId))
            {
                return new StudentCourseRequestResultDto
                {
                    Success = false,
                    Message = "Course drop is not allowed for the current registration status."
                };
            }
        }
        catch (Exception exception)
        {
            _logger.LogError(
                exception,
                "Failed to check the current registration for student {StudentId} and course offering {CourseOfferingId}.",
                studentId,
                courseOfferingId);
            return new StudentCourseRequestResultDto
            {
                Success = false,
                Message = "Unable to check the student's current course registration."
            };
        }

        var newStudentCourse = new StudentCourse
        {
            UserId = studentId,
            CourseOfferingId = courseOfferingId,
            StatusId = (int)RegistrationStatusCodeENUM.Dropped,
            SubmittedByUserId = studentId,
            CreatedAt = DateTime.UtcNow
        };

        try
        {
            await _studentCourseDbAccess.CreateAsync(newStudentCourse);
            return new StudentCourseRequestResultDto
            {
                Success = true,
                Message = "Course dropped successfully."
            };
        }
        catch (Exception exception)
        {
            _logger.LogError(
                exception,
                "Failed to create the course drop for student {StudentId} and course offering {CourseOfferingId}.",
                studentId,
                courseOfferingId);
            return new StudentCourseRequestResultDto
            {
                Success = false,
                Message = "Unable to submit the course drop."
            };
        }
    }
    
}

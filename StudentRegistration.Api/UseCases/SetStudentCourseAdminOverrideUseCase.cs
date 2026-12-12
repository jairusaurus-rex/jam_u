using StudentRegistration.Api.DbAccess.Interfaces;
using StudentRegistration.Api.Enums;
using StudentRegistration.Api.Models;
using StudentRegistration.Api.DTOs;
using StudentRegistration.Api.UseCases.Interfaces;

namespace StudentRegistration.Api.UseCases;

public sealed class SetStudentCourseAdminOverrideUseCase : ISetStudentCourseAdminOverrideUseCase
{
    private readonly IStudentCourseDbAccess _studentCourseDbAccess;
    private readonly ILogger<SetStudentCourseAdminOverrideUseCase> _logger;

    public SetStudentCourseAdminOverrideUseCase(
        IStudentCourseDbAccess studentCourseDbAccess,
        ILogger<SetStudentCourseAdminOverrideUseCase> logger)
    {
        _studentCourseDbAccess = studentCourseDbAccess;
        _logger = logger;
    }

    public async Task<StudentCourseRequestResultDto> SetStudentCourseAdminOverrideAsync(AdminStudentCourseOverrideDto studentCourseInfo)
    {
        


        try
        {
            var newStudentCourse = new StudentCourse
            {
                UserId = studentCourseInfo.StudentId,
                CourseOfferingId = studentCourseInfo.CourseOfferedId,
                StatusId = studentCourseInfo.StatusId,
                SubmittedByUserId = studentCourseInfo.AdminId,
                CreatedAt = DateTime.UtcNow
            };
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
                "Failed to create the course change for student {StudentId} and course offering {CourseOfferingId} by admin {adminId}.",
                studentCourseInfo.StudentId,
                studentCourseInfo.CourseOfferedId,
                studentCourseInfo.AdminId);
            return new StudentCourseRequestResultDto
            {
                Success = false,
                Message = "Unable to submit the course change."
            };
        }
    }
    
}

using StudentRegistration.Api.DbAccess.Interfaces;
using StudentRegistration.Api.Enums;
using StudentRegistration.Api.Models;
using StudentRegistration.Api.DTOs;
using StudentRegistration.Api.UseCases.Interfaces;
using Microsoft.Extensions.Logging;

namespace StudentRegistration.Api.UseCases;

public sealed class SetStudentCourseRequestUseCase : ISetStudentCourseRequestUseCase
{
    private readonly IStudentCourseDbAccess _studentCourseDbAccess;
    private readonly ICourseDbAccess _courseDbAccess;
    private readonly ICourseOfferingDbAccess _courseOfferingDbAccess;
    private readonly ILogger<SetStudentCourseRequestUseCase> _logger;

    public SetStudentCourseRequestUseCase(
        IStudentCourseDbAccess studentCourseDbAccess,
        ICourseDbAccess courseDbAccess,
        ICourseOfferingDbAccess courseOfferingDbAccess,
        ILogger<SetStudentCourseRequestUseCase> logger)
    {
        _studentCourseDbAccess = studentCourseDbAccess;
        _courseDbAccess = courseDbAccess;
        _courseOfferingDbAccess = courseOfferingDbAccess;
        _logger = logger;
    }

    public async Task<StudentCourseRequestResultDto> SetStudentCourseRequestAsync(int studentId, int courseOfferingId)
    {
        try
        {
            var studentCourse = await _studentCourseDbAccess.GetStudentCourseByOfferingIdAsync(courseOfferingId, studentId);

            if (studentCourse != null && studentCourse.StatusId != (int)RegistrationStatusCodeENUM.Dropped)
            {
                return new StudentCourseRequestResultDto
                {
                    Success = false,
                    Message = "The student already has an active request or registration for this course offering."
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

        Course courseHistory;
        try
        {
            courseHistory = await _courseDbAccess.GetStudentCourseHistoryByOfferingIdAsync(courseOfferingId, studentId);

            var hasActiveCourse = courseHistory.CourseOfferings
                .SelectMany(courseOffering => courseOffering.StudentCourses)
                .Any(studentCourse => studentCourse.StatusId != (int)RegistrationStatusCodeENUM.Dropped);

            if (hasActiveCourse)
            {
                return new StudentCourseRequestResultDto
                {
                    Success = false,
                    Message = "The student is already registered for another offering of this course."
                };
            }
        }
        catch (Exception exception)
        {
            _logger.LogError(
                exception,
                "Failed to check course history for student {StudentId} and course offering {CourseOfferingId}.",
                studentId,
                courseOfferingId);
            return new StudentCourseRequestResultDto
            {
                Success = false,
                Message = "Unable to check the student's course history."
            };
        }

        var prerequisiteIds = 
            courseHistory.PrerequisiteCourses
            .Select(studentCourse => studentCourse.Id)
            .ToList();

        if(prerequisiteIds.Count > 0)
        {
            try
            {
                var passedPrerequisites = await _courseOfferingDbAccess.GetStudentOfferingsByCourseIdListAsync(prerequisiteIds, studentId);
                foreach(var prerequisiteId in prerequisiteIds)
                {
                    var hasPassedPrerequisite = passedPrerequisites
                        .SelectMany(courseOffering => courseOffering.StudentCourses)
                        .Any(studentCourse => studentCourse.CourseOffering.CourseId == prerequisiteId && studentCourse.StatusId == (int)RegistrationStatusCodeENUM.Passed);

                    if (!hasPassedPrerequisite)
                    {
                        return new StudentCourseRequestResultDto
                        {
                            Success = false,
                            Message = "The student has not passed all prerequisite courses."
                        };
                    }
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(
                    exception,
                    "Failed to check prerequisites for student {StudentId} and course offering {CourseOfferingId}.",
                    studentId,
                    courseOfferingId);
                return new StudentCourseRequestResultDto
                {
                    Success = false,
                    Message = "Unable to check the course prerequisites."
                };
            }
        }

        var newStudentCourse = new StudentCourse
        {
            UserId = studentId,
            CourseOfferingId = courseOfferingId,
            StatusId = (int)RegistrationStatusCodeENUM.Requested,
            SubmittedByUserId = studentId,
            CreatedAt = DateTime.UtcNow
        };

        try
        {
            await _studentCourseDbAccess.CreateAsync(newStudentCourse);
            return new StudentCourseRequestResultDto
            {
                Success = true,
                Message = "Course request submitted successfully."
            };
        }
        catch (Exception exception)
        {
            _logger.LogError(
                exception,
                "Failed to create the course request for student {StudentId} and course offering {CourseOfferingId}.",
                studentId,
                courseOfferingId);
            return new StudentCourseRequestResultDto
            {
                Success = false,
                Message = "Unable to submit the course request."
            };
        }
    }
    
}

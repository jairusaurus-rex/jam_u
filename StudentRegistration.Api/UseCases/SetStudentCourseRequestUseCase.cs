using StudentRegistration.Api.DbAccess.Interfaces;
using StudentRegistration.Api.Enums;
using StudentRegistration.Api.Models;
using StudentRegistration.Api.UseCases.Interfaces;

namespace StudentRegistration.Api.UseCases;

public sealed class SetStudentCourseRequestUseCase : ISetStudentCourseRequestUseCase
{
    private readonly IStudentCourseDbAccess _studentCourseDbAccess;
    private readonly ICourseDbAccess _courseDbAccess;
    private readonly ICourseOfferingDbAccess _courseOfferingDbAccess;

    public SetStudentCourseRequestUseCase(IStudentCourseDbAccess studentCourseDbAccess, ICourseDbAccess courseDbAccess, ICourseOfferingDbAccess courseOfferingDbAccess)
    {
        _studentCourseDbAccess = studentCourseDbAccess;
        _courseDbAccess = courseDbAccess;
        _courseOfferingDbAccess = courseOfferingDbAccess;
    }

    public async Task<bool> SetStudentCourseRequestAsync(int studentId, int courseOfferingId)
    {
        var studentCourse = await _studentCourseDbAccess.GetStudentCourseByOfferingIdAsync(courseOfferingId, studentId);

        if (studentCourse != null && studentCourse.StatusId != (int)RegistrationStatusCodeENUM.Dropped)
        {
            return false;
        }

        var courseHistory = await _courseDbAccess.GetStudentCourseHistoryByOfferingIdAsync(courseOfferingId, studentId);

        var hasActiveCourse = courseHistory.CourseOfferings
            .SelectMany(courseOffering => courseOffering.StudentCourses)
            .Any(studentCourse => studentCourse.StatusId != (int)RegistrationStatusCodeENUM.Dropped);

        if (hasActiveCourse)
        {
            return false;
        }
        var prerequisiteIds = 
            courseHistory.PrerequisiteCourses
            .Select(studentCourse => studentCourse.Id)
            .ToList();

        if(prerequisiteIds.Count > 0)
        {
            var passedPrerequisites = await _courseOfferingDbAccess.GetStudentOfferingsByCourseIdListAsync(prerequisiteIds, studentId);
            foreach(var prerequisiteId in prerequisiteIds)
            {
                var hasPassedPrerequisite = passedPrerequisites
                    .SelectMany(courseOffering => courseOffering.StudentCourses)
                    .Any(studentCourse => studentCourse.CourseOffering.CourseId == prerequisiteId && studentCourse.StatusId == (int)RegistrationStatusCodeENUM.Passed);

                if (!hasPassedPrerequisite)
                {
                    return false;
                }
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

        await _studentCourseDbAccess.CreateAsync(newStudentCourse);

        return true;
    }
    
}

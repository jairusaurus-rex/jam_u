using Microsoft.EntityFrameworkCore;
using StudentRegistration.Api.Data;
using StudentRegistration.Api.DbAccess.Interfaces;
using StudentRegistration.Api.DTOs;

namespace StudentRegistration.Api.DbAccess;

public sealed class CourseDbAccess : ICourseDbAccess
{
    private readonly StudentRegistrationDbContext _dbContext;

    public CourseDbAccess(StudentRegistrationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IEnumerable<CourseListDto>> GetByUserIdAsync(int userId)
    {
        var courseOfferings = await _dbContext.CourseOfferings
            .AsNoTracking()
            .Include(courseOffering => courseOffering.Course)
                .ThenInclude(course => course.PrerequisiteCourses)
            .Include(courseOffering => courseOffering.StudentCourses
                .Where(studentCourse => studentCourse.UserId == userId)
                .OrderByDescending(studentCourse => studentCourse.CreatedAt)
                .ThenByDescending(studentCourse => studentCourse.Id)
                .Take(1))
                .ThenInclude(studentCourse => studentCourse.Status)
            .ToListAsync();

        return courseOfferings.Select(courseOffering => new CourseListDto
        {
            Id = courseOffering.Course.Id,
            Name = courseOffering.Course.Name,
            CourseNumber = courseOffering.Course.CourseNumber,
            Department = courseOffering.Course.Department,
            Semester = courseOffering.Semester,
            Description = courseOffering.Course.Description ?? string.Empty,
            Year = courseOffering.Year,
            status = courseOffering.StudentCourses
                .FirstOrDefault()?.Status.Name ?? string.Empty,
            Prerequisites = courseOffering.Course.PrerequisiteCourses
                .Select(prerequisite => new CoursePrerequisitesDto
                {
                    Id = prerequisite.Id,
                    Name = prerequisite.Name,
                    CourseNumber = prerequisite.CourseNumber
                })
                .ToList()
        });
    }
}

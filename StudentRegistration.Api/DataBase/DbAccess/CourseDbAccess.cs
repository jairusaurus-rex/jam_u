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
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var courses = await _dbContext.Courses
            .AsNoTracking()
            .Include(course => course.PrerequisiteCourses)
            .Include(course => course.CourseOfferings
                .Where(courseOffering =>
                    courseOffering.StartDate > today ||
                    courseOffering.StudentCourses.Any(studentCourse => studentCourse.UserId == userId)))
            .ThenInclude(courseOffering => courseOffering.StudentCourses
                .Where(studentCourse => studentCourse.UserId == userId)
                .OrderByDescending(studentCourse => studentCourse.CreatedAt)
                .ThenByDescending(studentCourse => studentCourse.Id)
                .Take(1))
            .ThenInclude(studentCourse => studentCourse.Status)
            .ToListAsync();

        return courses.Select(course => new CourseListDto
        {
            Id = course.Id,
            Name = course.Name,
            CourseNumber = course.CourseNumber,
            Department = course.Department,
            Description = course.Description ?? string.Empty,
            Prerequisites = course.PrerequisiteCourses
                .Select(prerequisite => new CoursePrerequisitesDto
                {
                    Id = prerequisite.Id,
                    Name = prerequisite.Name,
                    CourseNumber = prerequisite.CourseNumber
                })
                .ToList(),
            CourseOfferings = course.CourseOfferings
                .Select(courseOffering => new CourseOfferingDto
                {
                    Id = courseOffering.Id,
                    Semester = courseOffering.Semester,
                    StartDate = courseOffering.StartDate,
                    Year = courseOffering.Year,
                    Status = courseOffering.StudentCourses
                        .FirstOrDefault()?.Status.Name ?? string.Empty
                })
                .ToList()
            
        });
    }
}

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
        var offerings = await _dbContext.CourseOfferings
            .AsNoTracking()
                .Where(co =>
                    co.StartDate > today ||
                    co.StudentCourses.Any(studentCourse => studentCourse.UserId == userId))
            .Include(co => co.Course)
            .ThenInclude(course => course.PrerequisiteCourses)
            .Include(co => co.StudentCourses
                .Where(studentCourse => studentCourse.UserId == userId)
                .OrderByDescending(studentCourse => studentCourse.CreatedAt)
                .ThenByDescending(studentCourse => studentCourse.Id)
                .Take(1))
            .ThenInclude(studentCourse => studentCourse.Status)
            .OrderBy(co => co.StartDate)
            .ToListAsync();

        return offerings.Select(offering => new CourseListDto
        {
            Id = offering.Course.Id,
            Name = offering.Course.Name,
            CourseNumber = offering.Course.CourseNumber,
            Department = offering.Course.Department,
            Description = offering.Course.Description ?? string.Empty,
            Semester = offering.Semester,
            StartDate = offering.StartDate,
            Year = offering.Year,
            Status = offering.StudentCourses.FirstOrDefault()?.Status?.Name ?? "",
            StatusId = offering.StudentCourses.FirstOrDefault()?.StatusId ?? 0,
            Prerequisites = offering.Course.PrerequisiteCourses
                .Select(prerequisite => new CoursePrerequisitesDto
                {
                    Id = prerequisite.Id,
                    Name = prerequisite.Name,
                    CourseNumber = prerequisite.CourseNumber
                })
                .ToList(),
        });
    }
}

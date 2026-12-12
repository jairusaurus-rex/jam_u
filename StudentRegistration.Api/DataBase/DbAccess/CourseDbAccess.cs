using Microsoft.EntityFrameworkCore;
using StudentRegistration.Api.Data;
using StudentRegistration.Api.DbAccess.Interfaces;
using StudentRegistration.Api.DTOs;
using StudentRegistration.Api.Models;

namespace StudentRegistration.Api.DbAccess;

public sealed class CourseDbAccess : ICourseDbAccess
{
    private readonly StudentRegistrationDbContext _dbContext;

    public CourseDbAccess(StudentRegistrationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    

    public async Task<Course> GetStudentCourseHistoryByOfferingIdAsync(int offeringId, int userId)
    {
        var courseOffering = await _dbContext.CourseOfferings
            .AsNoTracking()
            .FirstOrDefaultAsync(sc => sc.Id == offeringId);

        if (courseOffering is null)
        {
            throw new KeyNotFoundException($"Course offering {offeringId} was not found.");
        }

        var course = await _dbContext.Courses
            .AsNoTracking()
            .Include(c => c.PrerequisiteCourses)
            .Include(c => c.CourseOfferings)
            .ThenInclude(co => co.StudentCourses
            .Where(studentCourse => studentCourse.UserId == userId)
                .OrderByDescending(studentCourse => studentCourse.CreatedAt)
                .ThenByDescending(studentCourse => studentCourse.Id)
                .Take(1))
            .FirstOrDefaultAsync(c => c.Id == courseOffering.CourseId);

        return course ?? throw new KeyNotFoundException($"Course {courseOffering.CourseId} was not found.");
    }
}

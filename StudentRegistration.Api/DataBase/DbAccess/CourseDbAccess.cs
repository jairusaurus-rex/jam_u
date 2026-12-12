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
        var course = await _dbContext.CourseOfferings
            .AsNoTracking()
            .Where(co => co.Id == offeringId)
            .Select(co => co.Course)
            .Include(c => c.PrerequisiteCourses)
            .Include(c => c.CourseOfferings)
                .ThenInclude(co => co.StudentCourses
                    .Where(sc => sc.UserId == userId)
                    .OrderByDescending(sc => sc.CreatedAt)
                    .ThenByDescending(sc => sc.Id)
                    .Take(1))
            .FirstOrDefaultAsync();

        return course ?? throw new KeyNotFoundException(
            $"Course offering {offeringId} or its associated course was not found.");
    }
}

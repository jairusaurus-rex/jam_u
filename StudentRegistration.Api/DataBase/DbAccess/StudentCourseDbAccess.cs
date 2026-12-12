using Microsoft.EntityFrameworkCore;
using StudentRegistration.Api.Data;
using StudentRegistration.Api.DbAccess.Interfaces;
using StudentRegistration.Api.DTOs;
using StudentRegistration.Api.Models;

namespace StudentRegistration.Api.DbAccess;

public sealed class StudentCourseDbAccess : IStudentCourseDbAccess
{
    private readonly StudentRegistrationDbContext _dbContext;

    public StudentCourseDbAccess(StudentRegistrationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<StudentCourse?> GetStudentCourseByOfferingIdAsync(int offeringId, int userId)
    {
        return await _dbContext.StudentCourses
            .AsNoTracking()
            .Include(sc => sc.User)
            .Include(sc => sc.CourseOffering)
            .Include(sc => sc.Status)
            .Where(sc => sc.CourseOfferingId == offeringId && sc.UserId == userId)
            .OrderByDescending(sc => sc.CreatedAt)
            .ThenByDescending(sc => sc.Id)
            .FirstOrDefaultAsync();
    }

    public async Task<StudentCourse> CreateAsync(StudentCourse studentCourse)
    {
        await _dbContext.StudentCourses.AddAsync(studentCourse);
        await _dbContext.SaveChangesAsync();

        return studentCourse;
    }
}

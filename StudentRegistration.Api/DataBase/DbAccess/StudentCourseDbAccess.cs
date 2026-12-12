using Microsoft.EntityFrameworkCore;
using StudentRegistration.Api.Data;
using StudentRegistration.Api.DbAccess.Interfaces;
using StudentRegistration.Api.DTOs;
using StudentRegistration.Api.Enums;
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

    public async Task<IEnumerable<RequestCourseListDto>> GetRequestCourseListByUserIdAsync()
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        var latestStudentCourses = _dbContext.StudentCourses
            .AsNoTracking()
            .Where(sc => sc.CourseOffering.StartDate > today)
            .Where(sc => sc.StatusId == 1)
            .Where(sc => !_dbContext.StudentCourses.Any(other =>
                other.CourseOfferingId == sc.CourseOfferingId &&
                other.UserId == sc.UserId &&
                (
                    other.CreatedAt > sc.CreatedAt ||
                    (other.CreatedAt == sc.CreatedAt && other.Id > sc.Id)
                )
            ));

        return await latestStudentCourses
            .Select(sc => new RequestCourseListDto
            {
                StudentCourseId = sc.Id,
                OfferingId = sc.CourseOfferingId,
                CourseId = sc.CourseOffering.CourseId,
                StudentId = sc.UserId,
                CourseName = sc.CourseOffering.Course.Name,
                CourseNumber = sc.CourseOffering.Course.CourseNumber,
                StudentFirstName = sc.User.FirstName,
                StudentLastName = sc.User.LastName,
                Department = sc.CourseOffering.Course.Department,
                Semester = sc.CourseOffering.Semester,
                StartDate = sc.CourseOffering.StartDate,
                Year = sc.CourseOffering.Year,

                Prerequisites = sc.CourseOffering.Course.PrerequisiteCourses
                    .Select(prerequisite => new CoursePrerequisitesDto
                    {
                        Id = prerequisite.Id,
                        Name = prerequisite.Name,
                        CourseNumber = prerequisite.CourseNumber
                    })
                    .ToList(),

                StudentCourseHistory = sc.User.StudentCourseUsers
                    .Where(scu => !_dbContext.StudentCourses.Any(other =>
                        other.CourseOfferingId == scu.CourseOfferingId &&
                        other.UserId == scu.UserId &&
                        (
                            other.CreatedAt > scu.CreatedAt ||
                            (other.CreatedAt == scu.CreatedAt && other.Id > scu.Id)
                        )
                    ))
                    .Select(scu => new StudentCourseHistoryDto
                    {
                        CourseName = scu.CourseOffering.Course.Name,
                        CourseNumber = scu.CourseOffering.Course.CourseNumber,
                        IsPassed = scu.StatusId == (int)RegistrationStatusCodeENUM.Passed,
                        Status = scu.Status.Name,
                        StatusId = scu.StatusId,
                        year = scu.CourseOffering.Year,
                        Semester = scu.CourseOffering.Semester,
                        StartDate = scu.CourseOffering.StartDate
                    })
                    .OrderBy(scu => scu.StartDate)
                    .ToList()
            })
            .ToListAsync();
    }
}

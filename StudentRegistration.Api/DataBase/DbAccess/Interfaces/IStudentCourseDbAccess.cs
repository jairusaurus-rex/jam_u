using StudentRegistration.Api.DTOs;
using StudentRegistration.Api.Models;

namespace StudentRegistration.Api.DbAccess.Interfaces;

public interface IStudentCourseDbAccess
{
    Task<StudentCourse?> GetStudentCourseByOfferingIdAsync(int offeringId, int userId);
    Task<StudentCourse> CreateAsync(StudentCourse studentCourse);
    Task<IEnumerable<RequestCourseListDto>> GetRequestCourseListByUserIdAsync();
}

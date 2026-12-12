using StudentRegistration.Api.DTOs;
using StudentRegistration.Api.Models;

namespace StudentRegistration.Api.DbAccess.Interfaces;

public interface ICourseDbAccess
{
    
    Task<Course> GetStudentCourseHistoryByOfferingIdAsync(int offeringId, int userId);
}

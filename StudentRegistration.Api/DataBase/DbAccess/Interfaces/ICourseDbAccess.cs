using StudentRegistration.Api.DTOs;

namespace StudentRegistration.Api.DbAccess.Interfaces;

public interface ICourseDbAccess
{
    Task<IEnumerable<CourseListDto>> GetByUserIdAsync(int userId);
}

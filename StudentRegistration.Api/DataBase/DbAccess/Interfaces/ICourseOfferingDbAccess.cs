using StudentRegistration.Api.DTOs;
using StudentRegistration.Api.Models;

namespace StudentRegistration.Api.DbAccess.Interfaces;

public interface ICourseOfferingDbAccess
{
    Task<IEnumerable<CourseListDto>> GetListByUserIdAsync(int userId);
    Task<IEnumerable<CourseOffering>> GetStudentOfferingsByCourseIdListAsync(List<int> courseIdList, int userId);
}

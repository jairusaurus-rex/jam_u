using StudentRegistration.Api.DTOs;

namespace StudentRegistration.Api.UseCases.Interfaces;

public interface ISetStudentCourseAdminOverrideUseCase
{
    Task<StudentCourseRequestResultDto> SetStudentCourseAdminOverrideAsync(AdminStudentCourseOverrideDto studentCourseInfo, int adminId);
}
    
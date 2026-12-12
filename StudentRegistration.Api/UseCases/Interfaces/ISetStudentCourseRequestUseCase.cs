using StudentRegistration.Api.DTOs;

namespace StudentRegistration.Api.UseCases.Interfaces;

public interface ISetStudentCourseRequestUseCase
{
    Task<StudentCourseRequestResultDto> SetStudentCourseRequestAsync(int studentId, int courseId);
}

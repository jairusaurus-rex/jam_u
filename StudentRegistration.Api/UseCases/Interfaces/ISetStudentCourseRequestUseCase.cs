using StudentRegistration.Api.DTOs;

namespace StudentRegistration.Api.UseCases.Interfaces;

public interface ISetStudentCourseRequestUseCase
{
    Task<bool> SetStudentCourseRequestAsync(int studentId, int courseId);
}

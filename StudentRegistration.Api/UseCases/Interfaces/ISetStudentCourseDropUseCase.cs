using StudentRegistration.Api.DTOs;

namespace StudentRegistration.Api.UseCases.Interfaces;

public interface ISetStudentCourseDropUseCase
{
    Task<StudentCourseRequestResultDto> SetStudentCourseDropAsync(int studentId, int courseOfferingId);
}
    
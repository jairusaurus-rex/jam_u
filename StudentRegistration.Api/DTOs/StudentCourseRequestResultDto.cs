namespace StudentRegistration.Api.DTOs;

public sealed class StudentCourseRequestResultDto
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
}

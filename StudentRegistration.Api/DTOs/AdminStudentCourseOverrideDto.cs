namespace StudentRegistration.Api.DTOs;

public sealed class AdminStudentCourseOverrideDto
{
    public int StudentId { get; set; }
    public int CourseOfferedId { get; set; }
    public int AdminId { get; set; }
    public int StatusId { get; set;}
}

namespace StudentRegistration.Api.DTOs;

public sealed class StudentCourseHistoryDto
{
    public string CourseName { get; set; } = string.Empty;
    public string CourseNumber { get; set; } = string.Empty;
    public bool IsPassed { get; set; } = false;
    public string Status { get; set; } = string.Empty;
    public int StatusId { get; set; } = 0;
    public int year { get; set; } = 0;
    public string Semester { get; set; } = string.Empty;
    public DateOnly StartDate { get; set; } = DateOnly.MinValue;
}

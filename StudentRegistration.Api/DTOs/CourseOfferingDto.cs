namespace StudentRegistration.Api.DTOs;

public sealed class CourseOfferingDto
{
    public int Id { get; set; }
    public string Semester { get; set; } = string.Empty;
    public DateOnly? StartDate { get; set; }
    public int Year { get; set; } = 0;
    public string Status { get; set; } = string.Empty;

}

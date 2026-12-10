namespace StudentRegistration.Api.DTOs;

public sealed class CoursePrerequisitesDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string CourseNumber { get; set; } = string.Empty;
    public bool IsPassed { get; set; } = false;
}

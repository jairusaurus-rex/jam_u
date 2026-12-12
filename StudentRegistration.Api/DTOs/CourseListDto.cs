namespace StudentRegistration.Api.DTOs;

public sealed class CourseListDto
{

    public int OfferingId { get; set; }
    public int CourseId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string CourseNumber { get; set; } = string.Empty;

    public string Department { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Semester { get; set; } = string.Empty;
    public DateOnly? StartDate { get; set; }
    public int Year { get; set; } = 0;
    public string Status { get; set; } = string.Empty;
    public int StatusId { get; set; } = 0;

    public IEnumerable<CoursePrerequisitesDto> Prerequisites { get; set; } = new List<CoursePrerequisitesDto>();
}

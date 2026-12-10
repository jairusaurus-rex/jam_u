namespace StudentRegistration.Api.DTOs;

public sealed class CourseListDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string CourseNumber { get; set; } = string.Empty;

    public string Department { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public IEnumerable<CoursePrerequisitesDto> Prerequisites { get; set; } = new List<CoursePrerequisitesDto>();
    public IEnumerable<CourseOfferingDto> CourseOfferings { get; set; } = new List<CourseOfferingDto>();
}

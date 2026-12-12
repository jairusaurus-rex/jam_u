namespace StudentRegistration.Api.DTOs;

public sealed class RequestCourseListDto
{
    public int StudentCourseId { get; set; }
    public int OfferingId { get; set; }
    public int CourseId { get; set; }
    public int StudentId  { get; set; }
    public string CourseName { get; set; } = string.Empty;
    public string CourseNumber { get; set; } = string.Empty;
    public string StudentFirstName { get; set; } = string.Empty;
    public string StudentLastName { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string Semester { get; set; } = string.Empty;
    public DateOnly StartDate { get; set; }
    public int Year { get; set; } = 0;

    public IEnumerable<CoursePrerequisitesDto> Prerequisites { get; set; } = new List<CoursePrerequisitesDto>();
    public IEnumerable<StudentCourseHistoryDto> StudentCourseHistory { get; set; } = new List<StudentCourseHistoryDto>();
}

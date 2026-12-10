using System;
using System.Collections.Generic;

namespace StudentRegistration.Api.Models;

public partial class CourseOffering
{
    public int Id { get; set; }

    public DateOnly? StartDate { get; set; }

    public string Semester { get; set; } = null!;

    public int Year { get; set; }

    public int CourseId { get; set; }

    public virtual Course Course { get; set; } = null!;

    public virtual ICollection<StudentCourse> StudentCourses { get; set; } = new List<StudentCourse>();
}

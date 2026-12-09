using System;
using System.Collections.Generic;

namespace StudentRegistration.Api.Models;

public partial class Course
{
    public int Id { get; set; }

    public string CourseNumber { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string Department { get; set; } = null!;

    public string Semester { get; set; } = null!;

    public int Year { get; set; }

    public string? Description { get; set; }

    public virtual ICollection<StudentCourse> StudentCourses { get; set; } = new List<StudentCourse>();

    public virtual ICollection<Course> Courses { get; set; } = new List<Course>();

    public virtual ICollection<Course> PrerequisiteCourses { get; set; } = new List<Course>();
}

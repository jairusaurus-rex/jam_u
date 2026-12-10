using System;
using System.Collections.Generic;

namespace StudentRegistration.Api.Models;

public partial class RegistrationStatus
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<StudentCourse> StudentCourses { get; set; } = new List<StudentCourse>();
}

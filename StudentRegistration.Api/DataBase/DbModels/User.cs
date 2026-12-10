using System;
using System.Collections.Generic;

namespace StudentRegistration.Api.Models;

public partial class User
{
    public int Id { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public bool IsAdmin { get; set; }

    public virtual ICollection<StudentCourse> StudentCourseSubmittedByUsers { get; set; } = new List<StudentCourse>();

    public virtual ICollection<StudentCourse> StudentCourseUsers { get; set; } = new List<StudentCourse>();
}

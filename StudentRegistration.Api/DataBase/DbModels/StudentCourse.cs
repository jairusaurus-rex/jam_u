using System;
using System.Collections.Generic;

namespace StudentRegistration.Api.Models;

public partial class StudentCourse
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int CourseOfferingId { get; set; }

    public int StatusId { get; set; }

    public int SubmittedByUserId { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual CourseOffering CourseOffering { get; set; } = null!;

    public virtual RegistrationStatus Status { get; set; } = null!;

    public virtual User SubmittedByUser { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}

namespace StudentRegistration.Api.Models;

public sealed class Student
{
    public int Id { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string Email { get; set; }
    public DateTime RegisteredAtUtc { get; set; }
}

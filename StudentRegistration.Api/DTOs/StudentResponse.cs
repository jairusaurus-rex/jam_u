namespace StudentRegistration.Api.DTOs;

public sealed record StudentResponse(
    int Id,
    string FirstName,
    string LastName,
    string Email,
    DateTime RegisteredAtUtc);

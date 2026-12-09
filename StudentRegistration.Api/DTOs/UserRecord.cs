namespace StudentRegistration.Api.DbAccess;

public sealed record UserRecord(
    int Id,
    string FirstName,
    string LastName,
    string Email);

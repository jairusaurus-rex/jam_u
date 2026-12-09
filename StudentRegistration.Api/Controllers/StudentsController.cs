using Microsoft.AspNetCore.Mvc;
using StudentRegistration.Api.DTOs;
using StudentRegistration.Api.UseCases;

namespace StudentRegistration.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly RegisterStudentUseCase _registerStudent;
    private readonly GetStudentUseCase _getStudent;

    public StudentsController(
        RegisterStudentUseCase registerStudent,
        GetStudentUseCase getStudent)
    {
        _registerStudent = registerStudent;
        _getStudent = getStudent;
    }

    [HttpPost]
    [ProducesResponseType<StudentResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<StudentResponse>> Register(
        RegisterStudentRequest request,
        CancellationToken cancellationToken)
    {
        var student = await _registerStudent.ExecuteAsync(request, cancellationToken);
        return Created($"/api/students/{student.Id}", student);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType<StudentResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<StudentResponse>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var student = await _getStudent.ExecuteAsync(id, cancellationToken);
        return student is null ? NotFound() : Ok(student);
    }
}

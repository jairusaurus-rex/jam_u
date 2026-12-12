using Microsoft.AspNetCore.Mvc;
using StudentRegistration.Api.DTOs;
using StudentRegistration.Api.UseCases.Interfaces;

namespace StudentRegistration.Api.Controllers;

[ApiController]
[Route("api/studentcourse")]
public sealed class StudentCoursesController : ControllerBase
{
    private readonly ISetStudentCourseRequestUseCase _setStudentCourseRequest;

    public StudentCoursesController(ISetStudentCourseRequestUseCase setStudentCourseRequest)
    {
        _setStudentCourseRequest = setStudentCourseRequest;
    }

    [HttpPost("request")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RequestCourse(
        [FromBody] StudentCourseRequestDto request)
    {
        if (request.StudentId <= 0 || request.CourseId <= 0)
        {
            return BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Invalid student or course ID.",
                Detail = "Student ID and course ID must be positive integers."
            });
        }

        var canRequestCourse = await _setStudentCourseRequest.SetStudentCourseRequestAsync(
            request.StudentId,
            request.CourseId);

        if (!canRequestCourse)
        {
            return BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Course request not allowed.",
                Detail = "The student already has an active request or registration for this course."
            });
        }

        return Ok();
    }
}

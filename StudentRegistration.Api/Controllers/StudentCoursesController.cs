using Microsoft.AspNetCore.Mvc;
using StudentRegistration.Api.DTOs;
using StudentRegistration.Api.UseCases.Interfaces;

namespace StudentRegistration.Api.Controllers;

[ApiController]
[Route("api/studentcourse")]
public sealed class StudentCoursesController : ControllerBase
{
    private readonly ISetStudentCourseRequestUseCase _setStudentCourseRequest;
    private readonly ISetStudentCourseDropUseCase _setStudentCourseDrop;

    public StudentCoursesController(ISetStudentCourseRequestUseCase setStudentCourseRequest, ISetStudentCourseDropUseCase setStudentCourseDrop)
    {
        _setStudentCourseRequest = setStudentCourseRequest;
        _setStudentCourseDrop = setStudentCourseDrop;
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

        var result = await _setStudentCourseRequest.SetStudentCourseRequestAsync(
            request.StudentId,
            request.CourseId);

        if (!result.Success)
        {
            return BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Course request not allowed.",
                Detail = result.Message
            });
        }

        return Ok(result);
    }


    [HttpPost("drop")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DropCourse(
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

        var result = await _setStudentCourseDrop.SetStudentCourseDropAsync(
            request.StudentId,
            request.CourseId);

        if (!result.Success)
        {
            return BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Course drop not allowed.",
                Detail = result.Message
            });
        }

        return Ok(result);
    }
}

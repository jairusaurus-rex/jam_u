using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentRegistration.Api.DTOs;
using StudentRegistration.Api.UseCases.Interfaces;

namespace StudentRegistration.Api.Controllers;

[ApiController]
[Route("api/studentcourse")]
public sealed class StudentCoursesController : ControllerBase
{
    private readonly IGetRequestedCoursesUseCase _getRequestedCourses;
    private readonly ISetStudentCourseRequestUseCase _setStudentCourseRequest;

    private readonly ISetStudentCourseDropUseCase _setStudentCourseDrop;
    private readonly ISetStudentCourseAdminOverrideUseCase _setStudentCourseAdminOverride;

    public StudentCoursesController(
        IGetRequestedCoursesUseCase getRequestedCourses, 
        ISetStudentCourseRequestUseCase setStudentCourseRequest, 
        ISetStudentCourseDropUseCase setStudentCourseDrop,
        ISetStudentCourseAdminOverrideUseCase setStudentCourseAdminOverride)
    {
        _getRequestedCourses = getRequestedCourses;
        _setStudentCourseRequest = setStudentCourseRequest;
        _setStudentCourseDrop = setStudentCourseDrop;
        _setStudentCourseAdminOverride = setStudentCourseAdminOverride;
    }

    [HttpPost("request")]
    [Authorize(Roles = "Student")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RequestCourse(
        [FromBody] StudentCourseRequestDto request)
    {
        if (request.StudentId <= 0 || request.CourseOfferedId <= 0)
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
            request.CourseOfferedId);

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
    [Authorize(Roles = "Student")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DropCourse(
        [FromBody] StudentCourseRequestDto request)
    {
        if (request.StudentId <= 0 || request.CourseOfferedId <= 0)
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
            request.CourseOfferedId);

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

    [HttpGet("requested")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType<IEnumerable<RequestCourseListDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<RequestCourseListDto>>> GetRequestedCourses()
    {

        try
        {
            var courses = await _getRequestedCourses.GetRequestedCoursesAsync();
            return Ok(courses);
        }
        catch (Exception)
        {
            return Problem(
                statusCode: StatusCodes.Status500InternalServerError,
                title: "Unable to retrieve courses.");
        }
    }


    [HttpPost("adminOverride")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> AdminOverride(
        [FromBody] AdminStudentCourseOverrideDto request)
    {
        if (request.StudentId <= 0 || request.CourseOfferedId <= 0 || request.AdminId <=0 || request.StatusId <= 0)
        {
            return BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Invalid student or course ID.",
                Detail = "All IDs must be positive integers."
            });
        }

        var result = await _setStudentCourseAdminOverride.SetStudentCourseAdminOverrideAsync(request);

        if (!result.Success)
        {
            return BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Course change not allowed.",
                Detail = result.Message
            });
        }

        return Ok(result);
    }

}
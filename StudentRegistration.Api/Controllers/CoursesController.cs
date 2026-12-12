using Microsoft.AspNetCore.Mvc;
using StudentRegistration.Api.DTOs;
using StudentRegistration.Api.UseCases.Interfaces;

namespace StudentRegistration.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class CoursesController : ControllerBase
{
    private readonly IGetCoursesByUserIdUseCase _getCoursesByUserId;

    public CoursesController(IGetCoursesByUserIdUseCase getCoursesByUserId)
    {
        _getCoursesByUserId = getCoursesByUserId;
    }

    [HttpGet("{userId}")]
    [ProducesResponseType<IEnumerable<CourseListDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<CourseListDto>>> GetCoursesByUserId(int userId)
    {
        if (userId <= 0)
        {
            return BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Invalid user ID.",
                Detail = "The user ID must be a positive integer."
            });
        }

        try
        {
            var courses = await _getCoursesByUserId.GetCoursesByUserIdAsync(userId);
            return Ok(courses);
        }
        catch (Exception)
        {
            return Problem(
                statusCode: StatusCodes.Status500InternalServerError,
                title: "Unable to retrieve courses.");
        }
    }

    
}

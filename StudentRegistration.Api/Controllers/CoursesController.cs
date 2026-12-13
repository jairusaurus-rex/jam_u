using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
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

    [HttpGet]
    [Authorize(Roles = "Student")]
    [ProducesResponseType<IEnumerable<CourseListDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<CourseListDto>>> GetCoursesByUserId()
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId) ||
            userId <= 0)
        {
            return Unauthorized(new ProblemDetails
            {
                Status = StatusCodes.Status401Unauthorized,
                Title = "Invalid user identity.",
                Detail = "The authenticated user ID is missing or invalid."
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

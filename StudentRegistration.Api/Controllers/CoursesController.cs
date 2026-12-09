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
    public async Task<ActionResult<IEnumerable<CourseListDto>>> GetCoursesByUserId(int userId)
    {
        var courses = await _getCoursesByUserId.GetCoursesByUserIdAsync(userId);
        return Ok(courses);
    }
}

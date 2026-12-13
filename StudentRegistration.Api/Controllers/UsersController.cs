using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentRegistration.Api.DTOs;
using StudentRegistration.Api.UseCases.Interfaces;

namespace StudentRegistration.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class UsersController : ControllerBase
{
    private readonly IGetUserInfoByUserId _getUserInfoByUserId;
    private readonly ILoginUseCase _login;

    public UsersController(
        IGetUserInfoByUserId getUserInfoByUserId,
        ILoginUseCase login)
    {
        _getUserInfoByUserId = getUserInfoByUserId;
        _login = login;
    }


    [HttpPost("login")]
    [ProducesResponseType<LoginResponseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<LoginResponseDto>> Login(
        [FromBody] LoginRequestDto request)
    {
        var result = await _login.ExecuteAsync(request);
        if (result is null)
        {
            return Unauthorized(new ProblemDetails
            {
                Status = StatusCodes.Status401Unauthorized,
                Title = "Invalid credentials.",
                Detail = "The email or password is incorrect."
            });
        }

        return Ok(result);
    }

    [HttpGet]
    [Authorize]
    [ProducesResponseType<IEnumerable<CourseListDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<CourseListDto>>> GetUserInfo()
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId) ||  userId <= 0)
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
            var courses = await _getUserInfoByUserId.GetUserInfoByUserIdAsync(userId);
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
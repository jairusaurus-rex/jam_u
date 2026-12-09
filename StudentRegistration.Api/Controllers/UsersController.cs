using Microsoft.AspNetCore.Mvc;
using StudentRegistration.Api.DTOs;
using StudentRegistration.Api.UseCases.Interfaces;

namespace StudentRegistration.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class UsersController : ControllerBase
{
    private readonly IGetAllUsersUseCase _getAllUsers;

    public UsersController(IGetAllUsersUseCase getAllUsers)
    {
        _getAllUsers = getAllUsers;
    }

    [HttpGet]
    [ProducesResponseType<IReadOnlyList<UserResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<UserResponse>>> GetAll(
        CancellationToken cancellationToken)
    {
        var users = await _getAllUsers.ExecuteAsync(cancellationToken);
        return Ok(users);
    }
}

using Application.Command.Logins;
using Application.Command.Registers;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace MyAppApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UserController : ControllerBase
{
    private readonly ISender _sender;
    public UserController(ISender sender)
    {
        _sender = sender;
    }
    [HttpPost("register")]
    public async Task<IActionResult> RegisterUser(UserRegisterCommend command, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(command, cancellationToken);
        if (result.IsSuccess)
        {
            return Ok(result);
        }
        return BadRequest(result);
    }
    [HttpPost("login")]
    public async Task<IActionResult> LoginUser(LoginCommend command, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(command, cancellationToken);
        if (result.IsSuccess)
        {
            return Ok(result);
        }
        return BadRequest(result);
    }
}

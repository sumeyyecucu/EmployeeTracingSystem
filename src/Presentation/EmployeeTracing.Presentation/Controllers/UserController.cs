using EmployeeTracing.Application.Features.Commands.User.CreateUser;
using EmployeeTracing.Application.Features.Commands.User.LoginUser;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeTracing.Presentation.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UserController : ControllerBase
{
    private readonly IMediator _mediator;

    public UserController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> RegisterUser([FromBody] CreateUserCommandRequest request)
    {
        CreateUserCommandResponse response = await _mediator.Send(request);
        return Ok(response);
    }
    
    [HttpPost("[action]")]
    public async Task<IActionResult> LoginUser([FromBody] LoginUserCommandRequest request)
    {
        LoginUserCommandResponse response = await _mediator.Send(request);
        return Ok(response);
    }

   
}
using EmployeeTracing.Application.Features.Commands.AuthorizationEndpoint.AssignRoleEndpoint;
using EmployeeTracing.Application.Features.Queries.AuthorizationEndpoint.GetRolesToEndpoint;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeTracing.MVC.Controllers;

public class AuthorizationEndpointsController : Controller
{
    private readonly IMediator _mediator;

    public AuthorizationEndpointsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> AssignRoleEndpoint(AssignRoleEndpointCommandRequest request)
    {
        request.Type= typeof(Program);
       var response = await  _mediator.Send(request);
       return RedirectToAction("Index", "ApplicationServices");
    }

    [HttpGet]
    public async Task<IActionResult> GetRolesToEndpointAsync([FromQuery] GetRolesToEndpointRequest request)
    {
        var roleNames = await _mediator.Send(request);
        return Json(new { roles = roleNames.Roles ?? new List<string>() });
    }
}
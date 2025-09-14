using EmployeeTracing.Application.Attributes;
using EmployeeTracing.Application.Features.Commands.AuthorizationEndpoint.AssignRoleEndpoint;
using EmployeeTracing.Application.Features.Queries.AuthorizationEndpoint.GetRolesToEndpoint;
using EmployeeTracing.Domain.Enums;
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
    [AuthorizeDefinition (Menu = "Yekilendirme" , Action = ActionType.Writing , Definition = "Rol Atama", PermissionKey = "Role.Assign")]
    public async Task<IActionResult> AssignRoleEndpoint(AssignRoleEndpointCommandRequest request)
    {
        request.Type= typeof(Program);
        var response = await  _mediator.Send(request);
        return RedirectToAction("Index", "ApplicationServices");
    }


    [HttpGet]
    [AuthorizeDefinition (Menu = "Yekilendirme" , Action = ActionType.Writing , Definition = "Rol Listeleme", PermissionKey = "Role.Assign")]
    public async Task<IActionResult> GetRolesToEndpointAsync([FromQuery] GetRolesToEndpointRequest request)
    {
        var roleNames = await _mediator.Send(request);
        return Json(new { roles = roleNames.Roles ?? new List<string>() });
    }
}
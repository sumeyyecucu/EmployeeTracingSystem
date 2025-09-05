using EmployeeTracing.Application.Attributes;
using EmployeeTracing.Application.Features.Queries.Role.GetAllRole;
using EmployeeTracing.Application.ServiceAbstractions.Configurations;
using EmployeeTracing.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeTracing.MVC.Controllers;


public class ApplicationServicesController : Controller
{
    private readonly IApplicationService _applicationService;
    private readonly IMediator _mediator;
    public ApplicationServicesController(IApplicationService applicationService, IMediator mediator)
    {
        _applicationService = applicationService;
        _mediator = mediator;
    }

    [HttpGet]
    [AuthorizeDefinition (Menu = "Application Services" , Action = ActionType.Reading , Definition = "Yetkileri Listeleme")]
    public async Task<IActionResult> Index()
    {
        var datas = _applicationService.GetAuthorizeDefinitionEndpoint(typeof(Program));
        var response = await _mediator.Send(new GetAllRoleQueryRequest());
        List<string> roleNames = new List<string>();
        foreach (var role in response)
            roleNames.Add(role.Name);
        ViewData["Roles"] = roleNames;
        return View("~/Views/ApplicationServices/Index.cshtml", datas);
            
    }
}
using System.Security.Claims;
using EmployeeTracing.Application.Features.Commands.User.AssignRoleToUser;
using EmployeeTracing.Application.Features.Commands.User.CreateUser;
using EmployeeTracing.Application.Features.Commands.User.LoginUser;
using EmployeeTracing.Application.Features.Commands.User.RefreshTokenLogin;
using EmployeeTracing.Application.Features.Queries.AppUser.GetAllUsers;
using EmployeeTracing.Application.Features.Queries.AppUser.GetRolesToUser;
using EmployeeTracing.Application.Features.Queries.AppUser.GetUserById;
using EmployeeTracing.Application.Features.Queries.Department.GetAllDepartments;
using EmployeeTracing.Application.Features.Queries.Role.GetAllRole;
using MediatR;
using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EmployeeTracing.MVC.Controllers;


public class UserController : Controller
{
    private readonly IMediator _mediator;

    public UserController(IMediator mediator)
    {
        _mediator = mediator;
    }
    
    [HttpGet]
    public async Task<IActionResult> Index(GetAllUsersQueryRequest request)
    {
        var users = await _mediator.Send(request);
        var roles = await _mediator.Send(new GetAllRoleQueryRequest());
        List<string> roleNames = new List<string>();
        foreach (var role in roles)
            roleNames.Add(role.Name);
        ViewData["Roles"] = roleNames;
        return View(users);
        
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult LoginUser()
    {
        return View(); 
    }

    [HttpPost]
    public async Task<IActionResult> LoginUser(LoginUserCommandRequest request)
    {
        LoginUserCommandResponse response = await _mediator.Send(request);
        return View("~/Views/Home/Index.cshtml");
    }
    
    [HttpGet("[action]")]
    public async Task<IActionResult> RefreshTokenLogin(RefreshTokenLoginCommandRequest request)
    {
        RefreshTokenLoginCommandResponse response = await _mediator.Send(request);
        return Ok(response);
    }
    [HttpPost("[action]")]
    public async Task<IActionResult> Logout( )
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("LoginUser", "User");
    }


    [HttpPost("[action]")]
    public async Task<IActionResult> AssignRoleToUser(AssignRoleToUserCommandRequest request)
    {
        await  _mediator.Send(request);
        return Ok();
    }
    
    [HttpGet("[action]")]
    public async Task<IActionResult> GetRolesToUser([FromQuery] GetRolesToUserQueryRequest request)
    {
        var response = await  _mediator.Send(request);
        return Ok(response);
    }
    [HttpGet]
    public async Task<IActionResult> Profile([FromQuery] GetUserByIdQueryRequest request)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        request.Id = userId;
        var response = await  _mediator.Send(request);
        return View(response);
    }
    
    private async Task<List<SelectListItem>> LoadDepartments()
    {
        var departments = await _mediator.Send(new GetAllDepartmentsQueryRequest());
        return departments
            .Select(d => new SelectListItem
            {
                Value = d.DepartmentId.ToString(),
                Text = d.DepartmentName
            })
            .ToList();
    }

    
    

   
}
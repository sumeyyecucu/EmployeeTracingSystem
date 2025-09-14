using System.Security.Claims;
using EmployeeTracing.Application.Attributes;
using EmployeeTracing.Application.Dtos.User.Create;
using EmployeeTracing.Application.Dtos.User.Update;
using EmployeeTracing.Application.Features.Commands.AppUser.AssignRoleToUser;
using EmployeeTracing.Application.Features.Commands.AppUser.CreateUser;
using EmployeeTracing.Application.Features.Commands.AppUser.DeleteUser;
using EmployeeTracing.Application.Features.Commands.AppUser.UpdateUser;
using EmployeeTracing.Application.Features.Commands.Inventory.UpdateInventory;
using EmployeeTracing.Application.Features.Commands.Upload.UploadPhoto.InventoryPhoto;
using EmployeeTracing.Application.Features.Queries.AppUser.GetAllUsers;
using EmployeeTracing.Application.Features.Queries.AppUser.GetRolesToUser;
using EmployeeTracing.Application.Features.Queries.AppUser.GetUserById;
using EmployeeTracing.Application.Features.Queries.Department.GetAllDepartments;
using EmployeeTracing.Application.Features.Queries.Inventory.GetInventoryById;
using EmployeeTracing.Application.Features.Queries.Role.GetAllRole;
using EmployeeTracing.Application.RequestDtos.User;
using EmployeeTracing.Domain.Enums;
using EmployeeTracing.MVC.ViewModels;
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
    [AuthorizeDefinition (Menu = "Kullanıcı", Action = ActionType.Reading , Definition = "Kullanıcıları Listele", PermissionKey = "User.List")]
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
    [HttpGet]
    [AuthorizeDefinition (Menu = "Kullanıcı", Action = ActionType.Writing , Definition = "Kullanıcı Oluşturma Formu", PermissionKey = "User.Create")]
    public async Task<IActionResult> Create()
    {
        ViewBag.Departments = await LoadDepartments();
        return View();
    }

    [HttpPost]
    [AuthorizeDefinition (Menu = "Kullanıcı", Action = ActionType.Writing , Definition = "Kullanıcı Oluşturma", PermissionKey = "User.Create")]
    public async Task<IActionResult> Create([FromForm] UserVm model)
    {
        var request = new CreateUserCommandRequest()
        {
            NameSurname = model.NameSurname,
            Email = model.Email,
            PhoneNumber = model.PhoneNumber,
            DepartmentId = model.DepartmentId,
            Password = model.Password,
            ConfirmPassword = model.ConfirmPassword,
        };
       
        await _mediator.Send(request);
        return RedirectToAction("Index");
        
    }
    [HttpGet]
    [AuthorizeDefinition (Menu = "Kullanıcı", Action = ActionType.Updating , Definition = "Kullanıcı Güncelleme Formu", PermissionKey = "User.Update")]
    public async Task<IActionResult> Edit(string id)
    {
        var inv = await _mediator.Send(new GetUserByIdQueryRequest() { Id = id });
        var vm =  new UserVm()
        {
            Id = id,
            NameSurname = inv.Name,
            Email = inv.Email,
            PhoneNumber = inv.Phone,
            DepartmentId = inv.DepartmentId
        };

        ViewBag.Departments = await LoadDepartments();
        return View(vm); // Edit.cshtml
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    [AuthorizeDefinition (Menu = "Kullanıcı", Action = ActionType.Updating , Definition = "Kullanıcı Güncelleme ", PermissionKey = "User.Update")]
    public async Task<IActionResult> Edit([FromForm] UserVm model)
    {
        var request = new UpdateUserCommandRequest()
        {
            Id = model.Id,
            NameSurname = model.NameSurname,
            Email = model.Email,
            UserName = model.Email,
            PhoneNumber = model.PhoneNumber,
            DepartmentId = model.DepartmentId,
        };
        
        await _mediator.Send(request);
        return RedirectToAction("Index");
    }
    
    [HttpPost]
    [AuthorizeDefinition (Menu = "Kullanıcı", Action = ActionType.Deleting , Definition = "Kullanıcı Silme", PermissionKey = "User.Delete")]
    public async Task<IActionResult> Delete(DeleteUserCommandRequest request)
    {
        await _mediator.Send(request);
        return Ok();
    }




    [HttpPost]
    [AuthorizeDefinition (Menu = "Kullanıcı", Action = ActionType.Writing , Definition = "Kullanıcıya Rol Atama", PermissionKey = "User.AssignRole")]
    public async Task<IActionResult> AssignRoleToUser(AssignRoleToUserCommandRequest request)
    {
        await  _mediator.Send(request);
        return Ok();
    }
    
    [HttpGet]
    [AuthorizeDefinition (Menu = "Kullanıcı", Action = ActionType.Writing , Definition = "Rol Listesi Getirme", PermissionKey = "User.AssignRole")]
    public async Task<IActionResult> GetRolesToUser([FromQuery] GetRolesToUserQueryRequest request)
    {
        var response = await  _mediator.Send(request);
        return Ok(response);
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
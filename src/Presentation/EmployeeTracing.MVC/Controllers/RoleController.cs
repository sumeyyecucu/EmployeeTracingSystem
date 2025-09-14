using EmployeeTracing.Application.Attributes;
using EmployeeTracing.Application.Features.Commands.Department.CreateDepartment;
using EmployeeTracing.Application.Features.Commands.Role.CreateRole;
using EmployeeTracing.Application.Features.Commands.Role.DeleteRole;
using EmployeeTracing.Application.Features.Commands.Role.UpdateRole;
using EmployeeTracing.Application.Features.Queries.Role.GetAllRole;
using EmployeeTracing.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeTracing.MVC.Controllers;


public class RoleController : Controller

{
    private readonly IMediator _mediator;

    public RoleController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet ("Create")]
    [AuthorizeDefinition (Menu = "Rol", Action = ActionType.Reading , Definition = "Rol Listele", PermissionKey = "Role.Get")]
    public async Task<IActionResult> Index()
    {
        var response = await _mediator.Send(new GetAllRoleQueryRequest());
        return View(response);
    }

    [HttpPost("Create")]
    [ValidateAntiForgeryToken]
    [AuthorizeDefinition (Menu = "Rol", Action = ActionType.Writing , Definition = "Rol Oluştur", PermissionKey = "Role.Create")]
    public async Task<IActionResult> Create(CreateRoleCommandRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(new { message = "Form geçersiz." });

        try
        {
            var resp = await _mediator.Send(request);
            return Ok(new { message = "Oluşturuldu.", id = resp.Id });
        }
        catch (InvalidOperationException ex)
        {
            // duplicate vs.
            return Conflict(new { message = ex.Message }); // 409
        }
        catch
        {
            return StatusCode(500, new { message = "Beklenmeyen bir hata." });
        }
    }


    [HttpPost("Delete")]
    [ValidateAntiForgeryToken]
    [AuthorizeDefinition (Menu = "Rol", Action = ActionType.Deleting , Definition = "Rol Sil", PermissionKey = "Role.Delete")]
    public async Task<IActionResult> Delete(DeleteRoleCommandRequest request)
    {
        if (request.Id == String.Empty)
            return BadRequest(new { message = "Id boş geldi" });
        await _mediator.Send(request);
        return Ok(new { message = "Silindi." });
    }

   

    

    
}
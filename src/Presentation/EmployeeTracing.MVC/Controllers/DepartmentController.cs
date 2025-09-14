using EmployeeTracing.Application.Attributes;
using EmployeeTracing.Application.Features.Commands.Department.CreateDepartment;
using EmployeeTracing.Application.Features.Commands.Department.DeleteDepartment;
using EmployeeTracing.Application.Features.Queries.Department.GetAllDepartments;
using EmployeeTracing.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeTracing.MVC.Controllers;

[Route("[controller]")]
public class DepartmentController : Controller
{
    private readonly IMediator _mediator;

    public DepartmentController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet ("Create")]
    public async Task<IActionResult> Index()
    {
        var response = await _mediator.Send(new GetAllDepartmentsQueryRequest());
        return View(response);
    }

    [HttpPost("Create")]
    [ValidateAntiForgeryToken]
    [AuthorizeDefinition (Menu = "Departman", Action = ActionType.Writing , Definition = "Departman Ekle",  PermissionKey = "Department.Create")]
    public async Task<IActionResult> Create(CreateDepartmentCommandRequest request)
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
    [AuthorizeDefinition (Menu = "Departman", Action = ActionType.Deleting , Definition = " Departman Sil", PermissionKey = "Department.Delete")]
    public async Task<IActionResult> Delete(DeleteDepartmentCommandRequest request)
    { 
        await _mediator.Send(request);
        return Ok();

    }
}
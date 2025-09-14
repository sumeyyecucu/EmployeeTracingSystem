using EmployeeTracing.Application.Attributes;
using EmployeeTracing.Application.Features.Commands.Leaves.CreateLeave;
using EmployeeTracing.Application.Features.Commands.Leaves.DeleteLeave;
using EmployeeTracing.Application.Features.Commands.Leaves.SetLeaveApproval;
using EmployeeTracing.Application.Features.Queries.Employee.GetAllEmployee;
using EmployeeTracing.Application.Features.Queries.Leaves.GetAllLeaves;
using EmployeeTracing.Application.Features.Queries.Leaves.GetLeaveById;
using EmployeeTracing.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EmployeeTracing.MVC.Controllers;


public class LeaveController : Controller
{
    private readonly IMediator _mediator;

    public LeaveController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [AuthorizeDefinition (Menu = "İzin", Action = ActionType.Reading , Definition = "İzinleri Listeleme", PermissionKey = "Leave.Get")]
    public async Task<IActionResult> Index(GetAllLeavesQueryRequest request)
    {
        var responses = await _mediator.Send(request);
        return View(responses);
        
    }
    
    [HttpGet]
    [AuthorizeDefinition (Menu = "İzin", Action = ActionType.Writing , Definition = "Yeni İzin Oluşturma Formu", PermissionKey = "Leave.Create")]
    public async Task<IActionResult> Create()
    {
        ViewBag.Employees = await LoadEmployees();
        return View();
    }
    [HttpPost]
    [AuthorizeDefinition (Menu = "İzin", Action = ActionType.Reading , Definition = "Yeni İzin Oluşturma", PermissionKey = "Leave.Create")]
    public async Task<IActionResult> Create(CreateLeaveCommandRequest request)
    {
        if (request.EmployeeId == Guid.Empty)
        {
            ModelState.AddModelError(nameof(request.EmployeeId), "Personel seçiniz.");
            ViewBag.Departments = await LoadEmployees();
            return View();
        }

        var response = await _mediator.Send(request);
        return Ok(new { success = true });
    }

    [HttpGet]
    [AuthorizeDefinition (Menu = "İzin", Action = ActionType.Reading , Definition = "İzin Detayı", PermissionKey = "Leave.Details")]
    public async Task<IActionResult> Details(GetLeaveByIdQueryRequest request)
    {
        var response= await _mediator.Send(request);
        return View(response);
    }

    [HttpPost]
    [AuthorizeDefinition (Menu = "İzin", Action = ActionType.Deleting , Definition = "İzin Silme", PermissionKey = "Leave.Delete")]
    public async Task<IActionResult> Delete(DeleteLeaveCommandRequest request)
    {
        await _mediator.Send(request);
        return Ok();
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    [AuthorizeDefinition (Menu = "İzin", Action = ActionType.Updating , Definition = "İzin Onaylama", PermissionKey = "Leave.Approve")]
    public async Task<IActionResult> SetApproval(Guid id, [BindRequired] bool approve, CancellationToken ct)
    {
        var result = await _mediator.Send(new SetLeaveApprovalCommandRequest() { Id = id, Approve = approve }, ct);

        TempData[result.Success ? "Success" : "Error"] = result.Message ?? 
                                                         (approve ? "İzin onaylandı." : "İzin reddedildi.");

        return RedirectToAction("Details", new { id });
    }
    private async Task<List<SelectListItem>> LoadEmployees(Guid? selectedId = null)
    {
        var employees = await _mediator.Send(new GetAllEmployeeQueryRequest());

        return employees.Select(d => new SelectListItem
        {
            Value = d.Id.ToString(),
            Text  = d.NameSurname,
            Selected = selectedId.HasValue && d.Id == selectedId.Value
        }).ToList();
    }
}
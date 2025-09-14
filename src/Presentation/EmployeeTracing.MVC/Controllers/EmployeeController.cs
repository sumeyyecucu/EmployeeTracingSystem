using EmployeeTracing.Application.Attributes;
using EmployeeTracing.Application.Features.Commands.Employee.CreateEmployee;
using EmployeeTracing.Application.Features.Commands.Employee.DeleteEmployee;
using EmployeeTracing.Application.Features.Commands.Employee.UpdateEmployee;
using EmployeeTracing.Application.Features.Employee.Commands.CreateEmployee;
using EmployeeTracing.Application.Features.Employee.Queries;
using EmployeeTracing.Application.Features.Queries.Department.GetAllDepartments;
using EmployeeTracing.Application.Features.Queries.Employee.GetEmployeeById;
using EmployeeTracing.Application.Features.Upload.Commands.GenericUpload;
using EmployeeTracing.Application.Features.Upload.Commands.UploadDocument;
using EmployeeTracing.Domain.Entities;
using EmployeeTracing.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EmployeeTracing.MVC.Controllers;



public class EmployeesController : Controller
{
    private readonly IMediator _mediator;

    public EmployeesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [AuthorizeDefinition (Menu = "Personel", Action = ActionType.Reading , Definition = "Personelleri Listele", PermissionKey = "Personal.Get")]
    public async Task<IActionResult> Index(GetEmployeeByStatusQueryRequest request)
    {
        var result = await _mediator.Send(request);
        ViewBag.Status = request.Status;
        return View(result);
    }


    [HttpGet]
    [AuthorizeDefinition (Menu = "Personel", Action = ActionType.Writing , Definition = "Personel Ekle" , PermissionKey = "Personal.Create")]
    public async Task<IActionResult> Create()
    {
        ViewBag.Departments = await LoadDepartments();
        return View(new UpdateEmployeeCommandRequest());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [AuthorizeDefinition (Menu = "Personel", Action = ActionType.Writing , Definition = "Personel Ekle",  PermissionKey = "Personal.Create")]
    public async Task<IActionResult> Create(CreateEmployeeCommandRequest request)
    {
        if (request.DepartmentId == Guid.Empty)
        {
            ModelState.AddModelError(nameof(request.DepartmentId), "Departman seçiniz.");
            ViewBag.Departments = await LoadDepartments();
            return View();
        }

        var resp = await _mediator.Send(request);
        return Ok(new { success = true });
    }

    [HttpGet]
    [AuthorizeDefinition (Menu = "Personel", Action = ActionType.Reading , Definition = "Personel Detayı Görüntüleme", PermissionKey = "Personal.Details")]
    public async Task<IActionResult> Details(GetEmployeeByIdQueryRequest request)
    {
        var result = await _mediator.Send(request);
        return View(result);
    }

    [HttpGet]
    [AuthorizeDefinition (Menu = "Personel", Action = ActionType.Writing , Definition = "Doküman Ekle" ,PermissionKey = "Personal.AddDocument")]
    public IActionResult AddDocument(Guid id)
    {
        var model = new UploadDocumentCommandRequest() { EmployeeId = id };
        return View("~/Views/Document/AddDocument.cshtml", model);
    }


    [HttpPost]
    [AuthorizeDefinition (Menu = "Personel", Action = ActionType.Writing , Definition = "Doküman Ekle" ,PermissionKey = "Personal.AddDocument")]
    public async Task<IActionResult> AddDocument(Guid id, string title, List<IFormFile> files)
    {
        if (files == null || !files.Any() || files.All(f => f == null || f.Length == 0))
        {
            ModelState.AddModelError("Files", "Lütfen en az bir dosya seçin.");
            return View("~/Views/Document/AddDocument.cshtml", new UploadDocumentCommandRequest()
            {
                EmployeeId = id,
                Title = title
            });
        }

        await _mediator.Send(new UploadDocumentCommandRequest()
        {
            EmployeeId = id,
            Title = title,
            Files = files
        });

        return RedirectToAction("Details", "Employees", new { id });
    }

    [HttpPost]
    [AuthorizeDefinition (Menu = "Personel", Action = ActionType.Deleting , Definition = "Personel Sil", PermissionKey = "Personal.Delete")]
    public async Task<IActionResult> Delete([FromBody] DeleteEmployeeCommandRequest request)
    {
        try
        {
            await _mediator.Send(request);
            return Ok();
        }
        catch (DbUpdateException ex)
        {
            var root = ex.GetBaseException()?.Message ?? ex.Message;
            // ör: "The DELETE statement conflicted with the REFERENCE constraint 'FK_Debits_Employees_EmployeeId' ..."
            return Conflict(new { message = root });
        }
    }
    [HttpGet]
    [AuthorizeDefinition (Menu = "Personel", Action = ActionType.Updating , Definition = "Personel Güncelle" , PermissionKey = "Personal.Update")]
    public async Task<IActionResult> Edit(Guid id)
    {
        var inv = await _mediator.Send(new GetEmployeeByIdQueryRequest() { Id = id });

        var vm =  new UpdateEmployeeCommandRequest()
        {
            Id = inv.Id,
            NameSurname = inv.NameSurname,
            Email = inv.Email,
            Phone =  inv.Phone,
            Address = inv.Address,
            Title = inv.Title,
            HireDate = inv.HireDate,
            TerminationDate = inv.TerminationDate,
            IsStudent = inv.IsStudent,
            IsStillWorking = inv.IsStillWorking,
            University = inv.University,
            Major =  inv.Major,
            Grade = inv.Grade,
            GraduationDate = inv.GraduationDate,
            DepartmentId = inv.DepartmentId,
        };

        ViewBag.Departments = await LoadDepartments();
        return View(vm); // Edit.cshtml
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    [AuthorizeDefinition (Menu = "Personel", Action = ActionType.Updating , Definition = "Personel Güncelle" , PermissionKey = "Personel.Update")]
    public async Task<IActionResult> Edit(UpdateEmployeeCommandRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(new { message = "Form geçersiz." });

        try
        {
            var response = await  _mediator.Send(request);
            return Ok(new { success = true });
            
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch
        {
            return StatusCode(500, new { message = "Beklenmeyen bir hata." });
        }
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

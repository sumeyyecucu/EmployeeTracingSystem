using EmployeeTracing.Application.Attributes;
using EmployeeTracing.Application.Features.Commands.Debit.CreateDebit;
using EmployeeTracing.Application.Features.Commands.Debit.DeleteDebit;
using EmployeeTracing.Application.Features.Commands.Debit.UpdateDebit;
using EmployeeTracing.Application.Features.Debit.Queries.GetActiveInventories;
using EmployeeTracing.Application.Features.Debit.Queries.GetDebitByEmployee;
using EmployeeTracing.Application.Features.Debit.Queries.GetTakenBackInventories;
using EmployeeTracing.Application.Features.Queries.Debit.GetAllDebits;
using EmployeeTracing.Application.Features.Queries.Debit.GetDebitById;
using EmployeeTracing.Application.Features.Queries.Employee.GetAllEmployee;
using EmployeeTracing.Application.Features.Queries.Employee.GetEmployeeById;
using EmployeeTracing.Application.Features.Queries.Inventory.GetAllInventories;
using EmployeeTracing.Application.Features.Upload.Commands.UploadPhoto.DebitPhoto;
using EmployeeTracing.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EmployeeTracing.MVC.Controllers;

public class DebitController : Controller
{
    private readonly IMediator _mediator;

    public DebitController(IMediator mediator)
    {
        _mediator = mediator;
    }
    
      [HttpGet]
      [AuthorizeDefinition (Menu = "Zimmet", Action = ActionType.Reading , Definition = "Zimmetleri Listele" ,PermissionKey = "Debit.GetAllDebits")]
       public async Task<IActionResult> Index(Guid? employeeId, int? statusActive, int? statusPassive)
        {
            ViewBag.EmployeeList = await LoadEmployees(employeeId);
            
            ViewBag.ActiveChecked  = (statusActive == 1)  || (statusActive == null && statusPassive == null);
            ViewBag.PassiveChecked = (statusPassive == 1) || (statusActive == null && statusPassive == null);

            var query = new GetAllDebitsQueryRequest
            {
                EmployeeId  = employeeId,
                OnlyActive  = statusActive == 1,
                OnlyPassive = statusPassive == 1
            };

            var list = await _mediator.Send(query);
            return View(list);
        }

    
    [HttpGet]
    [AuthorizeDefinition (Menu = "Zimmet", Action = ActionType.Writing , Definition = "Zimmet Oluşturma Formu", PermissionKey = "Debit.Create")]
    public async Task<IActionResult> Create()
    {
        ViewBag.Employees = await LoadEmployees();
        ViewBag.Inventories = await LoadInventories();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [AuthorizeDefinition (Menu = "Zimmet", Action = ActionType.Writing , Definition = "Yeni Zimmet" , PermissionKey = "Debit.Create")]
    public async Task<IActionResult> Create(CreateDebitCommandRequest request,
        [FromForm] List<IFormFile> Photos)
    {
        if (request.EmployeeId == Guid.Empty && request.InventoryId == Guid.Empty)
        {
            ModelState.AddModelError(nameof(request.EmployeeId), "Personel seçiniz.");
            ViewBag.Employees = await LoadEmployees();
            ModelState.AddModelError(nameof(request.InventoryId), "Envanter seçiniz.");
            ViewBag.Inventories = await LoadInventories();
            return View(new UpdateDebitCommandRequest());
        }
        
        var createResp = await _mediator.Send(request);

        if (Photos?.Any() == true)
        {
            await _mediator.Send(new UploadDebitPhotoCommandRequest
            {
                DebitId = createResp.Id,
                Files = Photos
            });
        }

        return Ok(new { success = true });
    }
    [HttpGet]
    [AuthorizeDefinition (Menu = "Zimmet", Action = ActionType.Reading , Definition = "Zimmet Detayını Getirme" , PermissionKey = "Debit.Detail")]
    public async Task<IActionResult> Details(GetDebitByIdQueryRequest request)
    {
        GetDebitByIdQueryResponse result = await _mediator.Send(request);
        return View(result);
    }
    [HttpGet]
    [AuthorizeDefinition (Menu = "Zimmet", Action = ActionType.Updating , Definition = "Zimmet Güncelleme Formu", PermissionKey = "Debit.Update")]
    public async Task<IActionResult> Edit(Guid id)
    {
        var inv = await _mediator.Send(new GetDebitByIdQueryRequest() { Id = id });

        var vm =  new UpdateDebitCommandRequest()
        {
            Id = inv.Id,
            InventoryId = inv.InventoryId,
            EmployeeId = inv.EmployeeId,
            DeliveryDate = inv.DeliveryDate,
            RevocationDate = inv.RevocationDate,
            ExistingPhotos = inv.PhotoDtos,
        };

        ViewBag.Employees = await LoadEmployees();
        ViewBag.Inventories = await LoadInventories();
        return View(vm); // Edit.cshtml
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    [AuthorizeDefinition (Menu = "Zimmet", Action = ActionType.Updating , Definition = "Zimmet Güncelle",PermissionKey = "Debit.Update")]
    public async Task<IActionResult> Edit(UpdateDebitCommandRequest request, List<IFormFile> Photos)
    {
        if (!ModelState.IsValid)
            return BadRequest(new { message = "Form geçersiz." });

        try
        {
            if (Photos?.Any() == true)
            {
                await _mediator.Send(new UploadDebitPhotoCommandRequest
                {
                    DebitId = request.Id,
                    Files = Photos
                });
                await _mediator.Send(request);
            }
            await  _mediator.Send(request);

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
    [HttpPost]
    [AuthorizeDefinition (Menu = "Zimmet", Action = ActionType.Deleting , Definition = "Zimmet Sil", PermissionKey = "Debit.Delete")]
    public async Task<IActionResult> Delete([FromForm] DeleteDebitCommandRequest request)
    {
        try
        {
            await _mediator.Send(request);   // handler RemoveAsync + SaveAsync
            return Ok();
        }
        catch (DbUpdateException ex) // FK / constraint tipik
        {
            var root = ex.GetBaseException()?.Message ?? ex.Message;
            return Conflict(new { message = root }); // 409
        }
        catch (Exception ex)
        {
            // _logger.LogError(ex, "Debit delete failed. Id {Id}", request?.Id);
            return StatusCode(500, new { message = "Sunucu hatası. Loglara bakınız." });
        }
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

    private async Task<List<SelectListItem>> LoadInventories()
    {
        var inventories = await _mediator.Send(new GetAllInventoriesQueryRequest());
        return inventories
            .Select(d => new SelectListItem
            {
                Value = d.Id.ToString(),
                Text = d.Brand + " " +d.Model+ " (" + d.SerialNumber + ")",
            })
            .ToList();
    }


}

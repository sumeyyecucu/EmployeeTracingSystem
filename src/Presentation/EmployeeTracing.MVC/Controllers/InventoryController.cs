using EmployeeTracing.Application.Attributes;
using EmployeeTracing.Application.Features.Commands.Inventory.CreateInventory;
using EmployeeTracing.Application.Features.Commands.Inventory.DeleteInventory;
using EmployeeTracing.Application.Features.Commands.Inventory.UpdateInventory;
using EmployeeTracing.Application.Features.Commands.Upload.UploadPhoto.InventoryPhoto; 
using EmployeeTracing.Application.Features.Queries.Inventory.GetAllInventories;
using EmployeeTracing.Application.Features.Queries.Inventory.GetInventoryById;
using EmployeeTracing.Application.Features.Queries.InventoryType.GetAllInventoryType;
using EmployeeTracing.Application.Repositories.InventoryRepo;
using EmployeeTracing.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EmployeeTracing.MVC.Controllers;



public class InventoryController : Controller
{
    private readonly IMediator _mediator;
    

    public InventoryController(IMediator mediator)
    {
        _mediator = mediator;
        
    }

    [HttpGet]
    [AuthorizeDefinition (Menu = "Envanter", Action = ActionType.Reading , Definition = "Envanterleri Listele", PermissionKey = "Inventory.Get" )]
    
    public async Task<IActionResult> Index(GetAllInventoriesQueryRequest request)
    {
        List<GetAllInventoriesQueryResponse> response = await _mediator.Send(request);
        return View(response);
    }

    [HttpGet]
    [AuthorizeDefinition (Menu = "Envanter", Action = ActionType.Writing , Definition = "Envanter Oluşturma Formu", PermissionKey = "Inventory.Create" )]
    public async Task<IActionResult> Create()
    {
        ViewBag.InventoryTypes = await LoadInventoryTypes();
        return View();
    }

    [HttpPost]
    [AuthorizeDefinition (Menu = "Envanter", Action = ActionType.Writing , Definition = "Yeni Envanter", PermissionKey = "Inventory.Create" )]
    public async Task<IActionResult> Create(CreateInventoryCommandRequest request,
        [FromForm] List<IFormFile> Photos)
    {
        if (request.InventoryTypeId == Guid.Empty)
        {
            ModelState.AddModelError(nameof(request.InventoryTypeId), "Envanter tipi seçiniz.");
            ViewBag.InventoryTypes = await LoadInventoryTypes();
            return View(new UpdateInventoryCommandRequest());
        }
        
        var createResp = await _mediator.Send(request);
       

        if (Photos?.Any() == true)
        {
            await _mediator.Send(new UploadInventoryPhotoCommandRequest
            {
                InventoryId = createResp.InventoryId,
                Files = Photos
            });
        }
        Console.WriteLine($"Photos Count: {Photos?.Count ?? 0}");

        return Ok(new { success = true });
    }

    [HttpGet]
    [AuthorizeDefinition (Menu = "Envanter", Action = ActionType.Reading , Definition = "Envanter Detayları",  PermissionKey = "Inventory.Details" )]
    public async Task<IActionResult> Details(GetInventoryByIdQueryRequest request)
    {
        GetInventoryByIdQueryResponse result = await _mediator.Send(request);
        return View(result);
    }

    [HttpPost]
    [AuthorizeDefinition (Menu = "Envanter", Action = ActionType.Deleting , Definition = "Envanter Sil", PermissionKey = "Inventory.Delete" )]
    public async Task<IActionResult> Delete(DeleteInventoryCommandRequest request)
    {
        await _mediator.Send(request);
        return Ok();
    }
    
    [HttpGet]
    [AuthorizeDefinition (Menu = "Envanter", Action = ActionType.Updating , Definition = "Envanter Güncelleme Formu", PermissionKey = "Inventory.Update" )]
    public async Task<IActionResult> Edit(Guid id)
    {
        var inv = await _mediator.Send(new GetInventoryByIdQueryRequest { Id = id });

        var vm =  new UpdateInventoryCommandRequest
        {
            Id = inv.Id,
            Brand = inv.Brand,
            Model = inv.Model,
            SerialNumber = inv.SerialNumber,
            State = inv.State,
            InventoryTypeId = inv.InventoryTypeId,
            ExistingPhotos = inv.PhotoDtos,
        };

        ViewBag.InventoryTypes = await LoadInventoryTypes();
        return View(vm); // Edit.cshtml
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    [AuthorizeDefinition (Menu = "Envanter", Action = ActionType.Updating , Definition = "Envanter Güncelleme", PermissionKey = "Inventory.Update" )]
    public async Task<IActionResult> Edit(UpdateInventoryCommandRequest request, List<IFormFile> Photos)
    {
        if (!ModelState.IsValid)
            return BadRequest(new { message = "Form geçersiz." });

        try
        {
            if (Photos?.Any() == true)
            {
                await _mediator.Send(new UploadInventoryPhotoCommandRequest
                {
                    InventoryId = request.Id,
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



    private async Task<List<SelectListItem>> LoadInventoryTypes()
    {
        var inventoryTypes = await _mediator.Send(new GetAllInventoryTypeQueryRequest());
        return inventoryTypes
            .Select(d => new SelectListItem
            {
                Value = d.InventoryTypeId.ToString(),
                Text = d.InventoryTypeName
            })
            .ToList();
    }
    
}






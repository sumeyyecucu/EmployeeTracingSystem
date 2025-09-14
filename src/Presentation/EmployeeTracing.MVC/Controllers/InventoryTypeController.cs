using EmployeeTracing.Application.Attributes;
using EmployeeTracing.Application.Features.Commands.InventoryType.CreateInventoryType;
using EmployeeTracing.Application.Features.Commands.InventoryType.DeleteInventoryType;
using EmployeeTracing.Application.Features.Queries.InventoryType.GetAllInventoryType;
using EmployeeTracing.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeTracing.MVC.Controllers;

[Route("[controller]")]
public class InventoryTypeController : Controller
{
    private readonly IMediator _mediator;

    public InventoryTypeController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet ("Create")]
    [AllowAnonymous]
    public async Task<IActionResult> Index()
    {
        var response = await _mediator.Send(new GetAllInventoryTypeQueryRequest());
        return View(response);
    }

    [HttpPost("Create")]
    [ValidateAntiForgeryToken]
    [AuthorizeDefinition (Menu = "Envanter Türü", Action = ActionType.Writing , Definition = "Envanter Tipi Ekleme", PermissionKey = "InventoryType.Create")]
    public async Task<IActionResult> Create(CreateInventoryTypeCommandRequest request)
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
    [AuthorizeDefinition (Menu = "Envanter Türü", Action = ActionType.Deleting , Definition = "Envanter Tipi Silme", PermissionKey = "InventoryType.Delete")]
    public async Task Delete(DeleteInventoryTypeCommandRequest request)
    { 
        await _mediator.Send(request);
      
        
        
    }
    
}
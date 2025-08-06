using EmployeeTracing.Application.Features;
using EmployeeTracing.Application.Features.Inventory.Commands.CreateInventory;
using EmployeeTracing.Application.Features.Upload.Commands.UploadDocument;
using EmployeeTracing.Application.Features.Upload.Commands.UploadPhoto;
using EmployeeTracing.Application.Repositories.InventoryRepo;
using EmployeeTracing.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeTracing.Presentation.Controllers;

[Route("api/[controller]")]
[ApiController]
public class InventoryController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IInventoryReadRepo _ınventoryReadRepo;

    public InventoryController(IMediator mediator, IInventoryReadRepo ınventoryReadRepo)
    {
        _mediator = mediator;
        _ınventoryReadRepo = ınventoryReadRepo;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateInventoryCommandRequest request)
    {
        CreateInventoryCommandResponse response = await _mediator.Send(request);
        if (!response.Success)
        {
            return BadRequest("Ekleme başarısız");
        }
        return Ok("Ekleme başarılı");
    }
  
    }

   




using EmployeeTracing.Application.Features;
using EmployeeTracing.Application.Features.Inventory.Commands.CreateInventory;
using EmployeeTracing.Application.Features.Upload.Commands.UploadDocument;
using EmployeeTracing.Application.Features.Upload.Commands.UploadPhoto;
using EmployeeTracing.Application.Features.Upload.Commands.UploadPhoto.InventoryPhoto;
using EmployeeTracing.Application.Repositories.InventoryRepo;
using EmployeeTracing.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeTracing.MVC.Controllers;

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

    [HttpPost("upload-photo")]
    public async Task<IActionResult> UploadPhotos(
        [FromForm] Guid inventoryId,
        [FromForm] List<IFormFile> photos,
        [FromForm] string name)
    {
        var command = new UploadInventoryPhotoCommandRequest()
        {
            InventoryId = inventoryId,
            Files = photos,
            Title = name,
        };
        var result = await _mediator.Send(command);

        if (!result.IsUpload)
            return BadRequest("Yükleme başarısız.");

        return Ok(result.Paths);

    }
}






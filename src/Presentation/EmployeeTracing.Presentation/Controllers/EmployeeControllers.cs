using EmployeeTracing.Application.Features.Employee.Commands.CreateEmployee;
using EmployeeTracing.Application.Features.Employee.Queries;
using EmployeeTracing.Application.Features.UploadDocument.Commands;
using EmployeeTracing.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeTracing.Presentation.Controllers;

[Route("api/[controller]")]
[ApiController]
public class EmployeeControllers : ControllerBase
{
    private readonly IMediator _mediator;

    public EmployeeControllers(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> CreateEmployee([FromBody] CreateEmployeeCommandRequest request)
    {
        CreateEmployeeCommandResponse result = await _mediator.Send(request);
        if (!result.Success)
        {
            return BadRequest("Ekleme başarısız");
        }
        return Ok(result);
        
    }
    [HttpPost("upload-documents")]
    public async Task<IActionResult> UploadDocuments(
        [FromForm] Guid employeeId,
        [FromForm] List<IFormFile> files,
        [FromForm] string title)
    {
        var command = new UploadDocumentCommandRequest(files, title, employeeId);
        var result = await _mediator.Send(command);

        if (!result.IsUpload)
            return BadRequest("Yükleme başarısız.");

        return Ok("Evraklar başarıyla yüklendi.");
    }
    
    [HttpGet("get-active-employees")]
    public async Task<IActionResult> GetActiveEmployee([FromQuery] GetActiveEmployeeQueryRequest request)
    {
        var result = await _mediator.Send(request);
        return Ok(result);
    }
}

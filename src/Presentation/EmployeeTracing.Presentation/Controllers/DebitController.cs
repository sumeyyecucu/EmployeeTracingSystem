using EmployeeTracing.Application.Features.Debit.Queries.GetDebitByEmployee;
using EmployeeTracing.Application.Features.Upload.Commands.UploadPhoto.DebitPhoto;
using EmployeeTracing.Presentation.ResponseDtos.Upload;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeTracing.Presentation.Controllers;

[Route("api/[controller]")]
[ApiController]
public class DebitController : ControllerBase
{
    private readonly IMediator _mediator;

    public DebitController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("get_debit_by_employee")]
    public async Task<IActionResult> GetDebitByEmployee([FromQuery] GetDebitByEmployeeQueryRequest request)
    {
        var response = await _mediator.Send(request);
        return Ok(response);

    }
}
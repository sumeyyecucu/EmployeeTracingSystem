using EmployeeTracing.Application.Features.Debit.Queries.GetActiveInventories;
using EmployeeTracing.Application.Features.Debit.Queries.GetDebitByEmployee;
using EmployeeTracing.Application.Features.Debit.Queries.GetTakenBackInventories;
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

    [HttpGet("get_active_inventories")]
    public async Task<IActionResult> GetActiveInventories([FromQuery] GetActiveInventoriesQueryRequest request)
    {
        List < GetActiveInventoriesQueryResponse> responses = await _mediator.Send(request);
        return Ok(responses);
        
    }
    [HttpGet("get_taken_back_inventories")]
    public async Task<IActionResult> GetTakenBackInventories([FromQuery] GetTakenBackInventoriesQueryRequest request)
    {
        List<GetTakenBackInventoriesQueryResponse> responses = await _mediator.Send(request);
        return Ok(responses);
    }

}
using EmployeeTracing.Application.Features.Queries.Leaves.GetOnLeaveThisWeek;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeTracing.MVC.ViewComponents;

public class ThisWeekLeavesViewComponent : ViewComponent
{
    private readonly IMediator _mediator;
    public ThisWeekLeavesViewComponent(IMediator mediator) => _mediator = mediator;

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var list = await _mediator.Send(new GetOnLeaveThisWeekQueryRequest());
        return View(list); // /Views/Shared/Components/ThisWeekLeaves/Default.cshtml
    }
}
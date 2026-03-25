using EmployeeTracing.Application.Features.Debit.Queries.GetActiveInventories;
using EmployeeTracing.Application.Features.Queries.Department.GetAllDepartments;
using EmployeeTracing.Application.Features.Queries.Employee.GetActiveEmployeeCount;
using EmployeeTracing.Application.Features.Queries.Employee.GetAllEmployee;
using EmployeeTracing.Application.Features.Queries.Employee.GetEmployeeByDepartment;
using EmployeeTracing.Application.Features.Queries.Inventory.GetAllInventories;
using EmployeeTracing.Application.Features.Queries.Inventory.GetInventoryByType;
using EmployeeTracing.Application.Features.Queries.Leaves.GetOnLeaveThisWeek;
using EmployeeTracing.Application.Features.Queries.Leaves.GetOnLeaveToday;
using EmployeeTracing.MVC.ViewModels;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeTracing.MVC.Controllers;

public class DashboardController : Controller
{
    private readonly IMediator _mediator;

    public DashboardController(IMediator mediator)
    {
        _mediator = mediator;
    }
    [HttpGet]
    [AllowAnonymous]
    public async  Task<IActionResult> Index()
    {
        var totalEmployees = await _mediator.Send(new GetAllEmployeeQueryRequest());
        var activeEmployees = await _mediator.Send(new GetActiveEmployeeCountQueryRequest());
        var totalDepartment = await _mediator.Send(new GetAllDepartmentsQueryRequest());
        var onLeaveTodayCount = await _mediator.Send(new GetOnLeaveTodayQueryRequest());
        var activeInventories = await _mediator.Send(new GetActiveInventoriesQueryRequest());
        var totalInventories = await _mediator.Send(new GetAllInventoriesQueryRequest());
        var dashboardState = new DashboardStatsVm()
        {
            TotalEmployees = totalEmployees.Count,
            ActiveEmployees = activeEmployees.ActiveEmployeeCount,
            TotalDepartments = totalDepartment.Count,
            OnLeaveToday = onLeaveTodayCount.OnLeaveTodayCount,
            TotalUsedInventories = activeInventories.Count,
            TotalInventories = totalInventories.Count
        };
        return View(dashboardState);
    }

    
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> DeptDistribution()
    {
        var data = await _mediator.Send(new GetEmployeeByDepartmentQueryRequest());
        var dto = data.Select(x => new ChartItemVm { Label = x.DepartmentName, Value = x.Count });
        return Json(dto);
    }
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> InventoryTypeDistribution()
    {
        var data = await _mediator.Send(new GetInventoryByTypeQueryRequest());
        var dto = data.Select(x => new ChartItemVm { Label = x.TypeName, Value = x.Count });
        return Json(dto);
    }
   
}
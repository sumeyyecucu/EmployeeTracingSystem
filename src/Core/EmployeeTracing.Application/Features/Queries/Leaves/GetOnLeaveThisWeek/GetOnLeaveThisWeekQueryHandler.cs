using EmployeeTracing.Application.Repositories.LeaveRepo;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EmployeeTracing.Application.Features.Queries.Leaves.GetOnLeaveThisWeek;

public class GetOnLeaveThisWeekQueryHandler : IRequestHandler<GetOnLeaveThisWeekQueryRequest,List<GetOnLeaveThisWeekQueryResponse>>
{
    private readonly ILeaveReadRepo _leaveReadRepo;

    public GetOnLeaveThisWeekQueryHandler(ILeaveReadRepo leaveReadRepo)
    {
        _leaveReadRepo = leaveReadRepo;
    }

    public async Task<List<GetOnLeaveThisWeekQueryResponse>> Handle(GetOnLeaveThisWeekQueryRequest request,
        CancellationToken cancellationToken)
    {
        DateTime today = DateTime.Today;
        var diff = (7 + (today.DayOfWeek - DayOfWeek.Monday)) % 7;
        DateTime weekStart = today.AddDays(-1 * diff).Date;
        DateTime weekEnd = weekStart.AddDays(6).Date;
        var leaves = await _leaveReadRepo.GetAll().Where(leave =>
                (leave.StartDate >= weekStart && leave.StartDate <= weekEnd) || (leave.StartDate < weekStart && leave.EndDate > weekEnd))
            .Select(leave => new GetOnLeaveThisWeekQueryResponse
            {
                EmployeeName = leave.Employee.NameSurname,
                DepartmentName = leave.Employee.Department.DepartmentName,
                LeaveStartDate = leave.StartDate,
                LeaveEndDate = leave.EndDate,
                
            }).ToListAsync();
        return leaves;
    }
}
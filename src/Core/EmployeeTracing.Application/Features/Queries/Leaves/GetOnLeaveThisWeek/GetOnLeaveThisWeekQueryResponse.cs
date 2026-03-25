namespace EmployeeTracing.Application.Features.Queries.Leaves.GetOnLeaveThisWeek;

public class GetOnLeaveThisWeekQueryResponse
{
    public string? EmployeeName { get; set; }
    public string? DepartmentName { get; set; }
    public DateTime? LeaveStartDate { get; set; }
    public DateTime? LeaveEndDate { get; set; }
    
}
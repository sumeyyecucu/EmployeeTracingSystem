using System.ComponentModel.DataAnnotations.Schema;
using EmployeeTracing.Domain.Entities;
using EmployeeTracing.Domain.Enums;

namespace EmployeeTracing.Application.Features.Queries.Leaves.GetLeaveById;

public class GetLeaveByIdQueryResponse
{
    public Guid? Id { get; set; }
    public string? PersonalName { get; set; }
    public LeaveType? LeaveType { get; set; }
    [Column(TypeName = "date")]
    public DateTime StartDate { get; set; }
    [Column(TypeName = "date")]
    public DateTime EndDate { get; set; }
    public string? AddressDuringLeave { get; set; } 
    public int DayCount { get; set; } 
    public ApprovalState ApprovalState { get; set; } 
    public string? Description { get; set; }
}
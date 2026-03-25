using System.ComponentModel.DataAnnotations.Schema;
using EmployeeTracing.Domain.Entities;
using EmployeeTracing.Domain.Enums;

namespace EmployeeTracing.Application.Features.Queries.Leaves.GetAllLeaves;

public class GetAllLeavesQueryResponse
{
    public Guid Id { get; set; }
    public string? EmployeeName { get; set; }
    public LeaveType? LeaveType { get; set; }
    [Column(TypeName = "date")]
    public DateTime? StartDate { get; set; }
    [Column(TypeName = "date")]
    public DateTime? EndDate { get; set; }

    public ApprovalState ApprovalState { get; set; }

}
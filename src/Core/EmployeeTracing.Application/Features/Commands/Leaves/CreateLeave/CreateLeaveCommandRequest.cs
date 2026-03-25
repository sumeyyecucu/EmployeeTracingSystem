using EmployeeTracing.Domain.Entities;
using EmployeeTracing.Domain.Enums;
using MediatR;

namespace EmployeeTracing.Application.Features.Commands.Leaves.CreateLeave;

public class CreateLeaveCommandRequest : IRequest<CreateLeaveCommandResponse>
{
    public Guid Id { get; set; }
    public LeaveType? LeaveType { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int DayCount { get; set; }
    public string? AddressDuringLeave { get; set; }
    public string? Description { get; set; }
    public Guid EmployeeId { get; set; }
}
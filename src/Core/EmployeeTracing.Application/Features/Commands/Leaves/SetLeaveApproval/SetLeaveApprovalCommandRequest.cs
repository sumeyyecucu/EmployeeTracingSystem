using MediatR;

namespace EmployeeTracing.Application.Features.Commands.Leaves.SetLeaveApproval;

public class SetLeaveApprovalCommandRequest : IRequest<SetLeaveApprovalCommandResponse>
{
    public Guid Id { get; set; }
    public bool Approve { get; set; }
}
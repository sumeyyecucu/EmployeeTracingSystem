using EmployeeTracing.Application.Repositories.LeaveRepo;
using EmployeeTracing.Domain.Entities;
using MediatR;

namespace EmployeeTracing.Application.Features.Commands.Leaves.SetLeaveApproval;

public class SetLeaveApprovalCommandHandler : IRequestHandler<SetLeaveApprovalCommandRequest, SetLeaveApprovalCommandResponse>
{
    private readonly ILeaveReadRepo _leaveReadRepo;
    private readonly ILeaveWriteRepo _leaveWriteRepo;

    public SetLeaveApprovalCommandHandler(ILeaveReadRepo leaveReadRepo, ILeaveWriteRepo leaveWriteRepo)
    {
        _leaveReadRepo = leaveReadRepo;
        _leaveWriteRepo = leaveWriteRepo;
    }

    public async Task<SetLeaveApprovalCommandResponse> Handle(SetLeaveApprovalCommandRequest request, CancellationToken cancellationToken)
    {
        var leave = await _leaveReadRepo.GetByIdAsync(request.Id);
        if (leave is null)
            throw new Exception("Leave not found");
        if(request.Approve) 
            leave.SetApprovalState(ApprovalState.Approved);
        else 
            leave.SetApprovalState(ApprovalState.Denied);
        _leaveWriteRepo.Update(leave);
        await _leaveWriteRepo.SaveAsync();
        return new SetLeaveApprovalCommandResponse()
        {
            Success = true
        };

    }
    }

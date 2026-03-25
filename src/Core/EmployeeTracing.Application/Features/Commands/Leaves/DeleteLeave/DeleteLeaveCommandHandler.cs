using EmployeeTracing.Application.Repositories.LeaveRepo;
using MediatR;

namespace EmployeeTracing.Application.Features.Commands.Leaves.DeleteLeave;

public class DeleteLeaveCommandHandler : IRequestHandler<DeleteLeaveCommandRequest>
{
    private readonly ILeaveWriteRepo _leaveWriteRepo;

    public DeleteLeaveCommandHandler(ILeaveWriteRepo leaveWriteRepo)
    {
        _leaveWriteRepo = leaveWriteRepo;
    }

    public async Task Handle(DeleteLeaveCommandRequest request, CancellationToken cancellationToken)
    {
        await _leaveWriteRepo.RemoveAsync(request.Id);
        await _leaveWriteRepo.SaveAsync();
    }
}
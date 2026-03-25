using EmployeeTracing.Application.Repositories.LeaveRepo;
using EmployeeTracing.Domain.Entities;
using MediatR;

namespace EmployeeTracing.Application.Features.Commands.Leaves.CreateLeave;

public class CreateLeaveCommandHandler : IRequestHandler<CreateLeaveCommandRequest, CreateLeaveCommandResponse>
{
    private readonly ILeaveWriteRepo _leaveWriteRepo;

    public CreateLeaveCommandHandler(ILeaveWriteRepo leaveWriteRepo)
    {
        _leaveWriteRepo = leaveWriteRepo;
    }

    public async Task<CreateLeaveCommandResponse> Handle(CreateLeaveCommandRequest request,
        CancellationToken cancellationToken)
    {
        var id = Guid.NewGuid();
        var newLeave = LeaveEntity.Create(
            id,
            request.LeaveType,
            request.StartDate,
            request.EndDate,
            request.DayCount,
            request.AddressDuringLeave,
            request.Description,
            request.EmployeeId);
        await _leaveWriteRepo.AddAsync(newLeave);
        await _leaveWriteRepo.SaveAsync();
        return new CreateLeaveCommandResponse()
        {
            Id = newLeave.Id,
        };

    }
}
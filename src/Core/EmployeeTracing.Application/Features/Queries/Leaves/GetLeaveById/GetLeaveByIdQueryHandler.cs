using EmployeeTracing.Application.Repositories.LeaveRepo;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EmployeeTracing.Application.Features.Queries.Leaves.GetLeaveById;

public class GetLeaveByIdQueryHandler : IRequestHandler<GetLeaveByIdQueryRequest, GetLeaveByIdQueryResponse>
{
    private readonly ILeaveReadRepo _leaveReadRepo;

    public GetLeaveByIdQueryHandler(ILeaveReadRepo leaveReadRepo)
    {
        _leaveReadRepo = leaveReadRepo;
    }

    public async Task<GetLeaveByIdQueryResponse> Handle(GetLeaveByIdQueryRequest request, CancellationToken cancellationToken)
    {
        var leave = await _leaveReadRepo.Table.Include(x=>x.Employee)
            .FirstOrDefaultAsync(x => x.Id == request.Id);
        return  new GetLeaveByIdQueryResponse()
        { 
            Id = leave.Id,
            PersonalName = leave.Employee.NameSurname,
            LeaveType = leave.LeaveType,
            AddressDuringLeave = leave.AddressDuringLeave,
            ApprovalState = leave.ApprovalState,
            DayCount = leave.DayCount,
            Description = leave.Description,
            EndDate = leave.EndDate,
            StartDate = leave.StartDate
        };

    }
}
using EmployeeTracing.Application.Repositories.LeaveRepo;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EmployeeTracing.Application.Features.Queries.Leaves.GetAllLeaves;

public class GetAllLeavesQueryHandler :  IRequestHandler<GetAllLeavesQueryRequest, List<GetAllLeavesQueryResponse>>
{
    private readonly ILeaveReadRepo _leaveReadRepo;

    public GetAllLeavesQueryHandler(ILeaveReadRepo leaveReadRepo)
    {
        _leaveReadRepo = leaveReadRepo;
    }

    public async Task<List<GetAllLeavesQueryResponse>> Handle(GetAllLeavesQueryRequest request, CancellationToken cancellationToken)
    {
        var leaves = await _leaveReadRepo.GetAll()
            .Select(leave => new GetAllLeavesQueryResponse
            {
                Id = leave.Id,
                EmployeeName = leave.Employee.NameSurname,
                LeaveType = leave.LeaveType,
                StartDate = leave.StartDate,
                EndDate = leave.EndDate,
                ApprovalState = leave.ApprovalState,
            }).ToListAsync();
        
        return leaves;


    }
}
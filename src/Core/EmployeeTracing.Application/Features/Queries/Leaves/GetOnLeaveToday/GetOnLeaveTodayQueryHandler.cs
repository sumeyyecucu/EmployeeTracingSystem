using EmployeeTracing.Application.Repositories.LeaveRepo;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EmployeeTracing.Application.Features.Queries.Leaves.GetOnLeaveToday;

public class GetOnLeaveTodayQueryHandler : IRequestHandler<GetOnLeaveTodayQueryRequest, GetOnLeaveTodayQueryResponse>
{
    private readonly ILeaveReadRepo _leaveReadRepo;

    public GetOnLeaveTodayQueryHandler(ILeaveReadRepo leaveReadRepo)
    {
        _leaveReadRepo = leaveReadRepo;
    }

    public async Task<GetOnLeaveTodayQueryResponse> Handle(GetOnLeaveTodayQueryRequest request, CancellationToken cancellationToken)
    {
        var onLeavesToday = await _leaveReadRepo.GetAll().Where(leave => leave.StartDate <= DateTime.Now && leave.EndDate >= DateTime.Now).
            ToListAsync();
        int onLeaveCount = onLeavesToday.Count;

        return new()
        {
            OnLeaveTodayCount = onLeaveCount
        };
    }
}
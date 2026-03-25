using MediatR;

namespace EmployeeTracing.Application.Features.Queries.Leaves.GetOnLeaveToday;

public class GetOnLeaveTodayQueryRequest : IRequest<GetOnLeaveTodayQueryResponse>
{
    public int OnLeaveTodayCount { get; set; }
}
using MediatR;

namespace EmployeeTracing.Application.Features.Queries.Leaves.GetLeaveById;

public class GetLeaveByIdQueryRequest : IRequest<GetLeaveByIdQueryResponse>
{
    public Guid Id { get; set; }
    
}
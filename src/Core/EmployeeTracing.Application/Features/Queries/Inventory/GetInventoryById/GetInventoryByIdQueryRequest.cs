using MediatR;

namespace EmployeeTracing.Application.Features.Queries.Inventory.GetInventoryById;

public class GetInventoryByIdQueryRequest : IRequest<GetInventoryByIdQueryResponse>
{
    public Guid Id { get; set; }
    
}
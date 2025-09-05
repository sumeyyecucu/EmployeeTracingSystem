using MediatR;

namespace EmployeeTracing.Application.Features.Queries.Inventory;

public class GetAllInventoriesQueryRequest : IRequest<List<GetAllInventoriesQueryResponse>>
{
    
}
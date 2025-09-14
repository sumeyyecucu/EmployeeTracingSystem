using EmployeeTracing.Application.Features.Queries.Debit.GetActiveInventories;
using MediatR;

namespace EmployeeTracing.Application.Features.Debit.Queries.GetActiveInventories;

public class GetActiveInventoriesQueryRequest :  IRequest<List<GetActiveInventoriesQueryResponse>>
{
    
}
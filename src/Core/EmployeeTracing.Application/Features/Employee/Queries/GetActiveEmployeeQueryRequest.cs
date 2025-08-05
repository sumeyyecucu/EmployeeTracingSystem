using MediatR;

namespace EmployeeTracing.Application.Features.Employee.Queries;

public class GetActiveEmployeeQueryRequest : IRequest<List<GetActiveEmployeeQueryResponse>>
{
    public bool IsActive { get; set; }
}
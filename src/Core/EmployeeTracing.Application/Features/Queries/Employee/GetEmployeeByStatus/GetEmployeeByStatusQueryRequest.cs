using EmployeeTracing.Application.Features.Queries.Employee.GetActiveEmployee;
using MediatR;

namespace EmployeeTracing.Application.Features.Employee.Queries;

public class GetActiveEmployeeQueryRequest : IRequest<List<GetActiveEmployeeQueryResponse>>
{
    public string Status { get; set; } = "all";
}
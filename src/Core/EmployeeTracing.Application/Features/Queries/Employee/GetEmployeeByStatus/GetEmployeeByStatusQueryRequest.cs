using EmployeeTracing.Application.Features.Queries.Employee.GetActiveEmployee;
using MediatR;

namespace EmployeeTracing.Application.Features.Employee.Queries;

public class GetEmployeeByStatusQueryRequest : IRequest<List<GetEmployeeByStatusQueryResponse>>
{
    public string Status { get; set; } = "all";
}
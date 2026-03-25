using MediatR;

namespace EmployeeTracing.Application.Features.Queries.AppUser.GetUserById;

public class GetUserByIdQueryRequest : IRequest<GetUserByIdQueryResponse>
{
 public string? Id { get; set; }   
}
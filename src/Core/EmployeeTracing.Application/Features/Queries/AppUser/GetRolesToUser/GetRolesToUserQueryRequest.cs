using MediatR;

namespace EmployeeTracing.Application.Features.Queries.AppUser.GetRolesToUser;

public class GetRolesToUserQueryRequest : IRequest<GetRolesToUserQueryResponse>
{
    public string? UserId { get; set; }
}
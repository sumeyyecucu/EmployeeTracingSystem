using MediatR;

namespace EmployeeTracing.Application.Features.Queries.AuthorizationEndpoint.GetRolesToEndpoint;

public class GetRolesToEndpointRequest : IRequest<GetRolesToEndpointResponse>
{
    public string Code { get; set; }
    public string Menu {get; set;}
    
}
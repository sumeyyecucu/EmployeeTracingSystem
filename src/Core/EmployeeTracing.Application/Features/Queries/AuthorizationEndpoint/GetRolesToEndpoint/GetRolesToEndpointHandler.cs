using EmployeeTracing.Application.ServiceAbstractions.Token;
using MediatR;

namespace EmployeeTracing.Application.Features.Queries.AuthorizationEndpoint.GetRolesToEndpoint;

public class GetRolesToEndpointHandler : IRequestHandler<GetRolesToEndpointRequest, GetRolesToEndpointResponse>
{
    private readonly IAuthorizationEndpointService _authorizationEndpointService;

    public GetRolesToEndpointHandler(IAuthorizationEndpointService authorizationEndpointService)
    {
        _authorizationEndpointService = authorizationEndpointService;
    }

    public async Task<GetRolesToEndpointResponse> Handle(GetRolesToEndpointRequest request, CancellationToken cancellationToken)
    {
        var datas = await _authorizationEndpointService.GetRolesToEndpointAsync(request.Menu, request.Code);
        return new GetRolesToEndpointResponse()
        {
            Roles = datas
        };


    }
}
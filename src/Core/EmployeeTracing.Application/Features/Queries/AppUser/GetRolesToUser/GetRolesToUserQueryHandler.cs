using EmployeeTracing.Application.ServiceAbstractions;
using MediatR;

namespace EmployeeTracing.Application.Features.Queries.AppUser.GetRolesToUser;

public class GetRolesToUserQueryHandler : IRequestHandler<GetRolesToUserQueryRequest, GetRolesToUserQueryResponse>
{
    private readonly IUserServices _userServices;

    public GetRolesToUserQueryHandler(IUserServices userServices)
    {
        _userServices = userServices;
    }

    public async Task<GetRolesToUserQueryResponse> Handle(GetRolesToUserQueryRequest request, CancellationToken cancellationToken)
    {
        var roles = await _userServices.GetRolesToUser(request.UserId);
        return new GetRolesToUserQueryResponse
        {
            Roles = roles
        };
        
    }
}
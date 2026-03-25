using EmployeeTracing.Application.ServiceAbstractions;
using MediatR;

namespace EmployeeTracing.Application.Features.Queries.AppUser.GetAllUsers;

public class GetAllUsersQueryHandler : IRequestHandler<GetAllUsersQueryRequest, GetAllUsersQueryResponse>
{
    private readonly IUserServices _userServices;

    public GetAllUsersQueryHandler(IUserServices userServices)
    {
        _userServices = userServices;
    }

    public async Task<GetAllUsersQueryResponse> Handle(GetAllUsersQueryRequest request, CancellationToken cancellationToken)
    {
        var users = await _userServices.GetAllUser();
        return  new GetAllUsersQueryResponse
        {
            Users = users,
            TotalUsersCount = _userServices.GetTotalUsersCount
        };
    }
}
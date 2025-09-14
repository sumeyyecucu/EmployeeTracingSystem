using EmployeeTracing.Application.ServiceAbstractions;
using MediatR;

namespace EmployeeTracing.Application.Features.Commands.AppUser.AssignRoleToUser;

public class AssignRoleToUserCommandHandler : IRequestHandler<AssignRoleToUserCommandRequest, Unit>
{
    private readonly IUserServices _userServices;

    public AssignRoleToUserCommandHandler(IUserServices userServices)
    {
        _userServices = userServices;
    }

    public async Task<Unit> Handle(AssignRoleToUserCommandRequest? request, CancellationToken cancellationToken)
    {
        await _userServices.AssignRoleToAsync(request.UserId, request.Roles);
        return Unit.Value;
    }
}
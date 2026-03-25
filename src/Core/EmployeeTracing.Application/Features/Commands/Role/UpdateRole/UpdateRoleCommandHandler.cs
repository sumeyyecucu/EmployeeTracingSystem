using EmployeeTracing.Application.ServiceAbstractions;
using MediatR;

namespace EmployeeTracing.Application.Features.Commands.Role.UpdateRole;

public class UpdateRoleCommandHandler : IRequestHandler<UpdateRoleCommandRequest, Unit>
{
    private readonly IRoleService _roleService;

    public UpdateRoleCommandHandler(IRoleService roleService)
    {
        _roleService = roleService;
    }

    public Task<Unit> Handle(UpdateRoleCommandRequest request, CancellationToken cancellationToken)
    {
        _roleService.UpdateRole(request.Id, request.Name);
        return Unit.Task;
    }
}
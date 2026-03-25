using EmployeeTracing.Application.ServiceAbstractions;
using EmployeeTracing.Domain.Entities;
using MediatR;

namespace EmployeeTracing.Application.Features.Commands.Role.CreateRole;

public class CrateRoleCommandHandler : IRequestHandler<CreateRoleCommandRequest, CreateRoleCommandResponse>
{
    private readonly IRoleService _roleService;

    public CrateRoleCommandHandler(IRoleService roleService)
    {
        _roleService = roleService;
    }

    public async Task<CreateRoleCommandResponse> Handle(CreateRoleCommandRequest request, CancellationToken cancellationToken)
    {
        var role = new AppRole()
        {
            Name = request.Name,
        }; 
        await _roleService.CreateRole(role);
           return new CreateRoleCommandResponse()
           {
              Id = role.Id,
           };
    }
}



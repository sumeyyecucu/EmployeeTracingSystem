using EmployeeTracing.Application.ServiceAbstractions;
using MediatR;

namespace EmployeeTracing.Application.Features.Queries.Role.GetRoleById;

public class GetRoleByIdQueryHandler : IRequestHandler<GetRoleByIdQueryRequest, GetRoleByIdQueryResponse>
{
    private readonly IRoleService _roleService;

    public GetRoleByIdQueryHandler(IRoleService roleService)
    {
        _roleService = roleService;
    }

    public async Task<GetRoleByIdQueryResponse> Handle(GetRoleByIdQueryRequest request, CancellationToken cancellationToken)
    {
        var role=await  _roleService.GetRoleById(request.RoleId);
        return new GetRoleByIdQueryResponse
        {
            RoleId = role.id,
            RoleName = role.name
        };
    }
}
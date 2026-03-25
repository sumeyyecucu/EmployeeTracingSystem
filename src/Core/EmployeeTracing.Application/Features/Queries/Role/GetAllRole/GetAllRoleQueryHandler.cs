using EmployeeTracing.Application.ServiceAbstractions;
using MediatR;

namespace EmployeeTracing.Application.Features.Queries.Role.GetAllRole;

public class GetAllRoleQueryHandler :  IRequestHandler<GetAllRoleQueryRequest, List<GetAllRoleQueryResponse>>
{
    private readonly IRoleService _roleService;

    public GetAllRoleQueryHandler(IRoleService roleService)
    {
        _roleService = roleService;
    }

    public async Task<List<GetAllRoleQueryResponse>> Handle(GetAllRoleQueryRequest request, CancellationToken cancellationToken)
    {
        var roles = _roleService.GetAllRoles().Select(r=> new GetAllRoleQueryResponse
        {
            Id = r.Id, 
            Name = r.Name
        }).ToList();
        return roles;
        }
        
        

    }

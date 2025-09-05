using EmployeeTracing.Application.RequestDtos.Role;
using EmployeeTracing.Domain.Entities;

namespace EmployeeTracing.Application.ServiceAbstractions;

public interface IRoleService
{
    IQueryable<RoleDto> GetAllRoles();
    Task<(string id,string name)> GetRoleById(string id);
    Task<bool> CreateRole(AppRole role);
    Task<bool>  DeleteRole(string roleName);
    public  Task<bool> UpdateRole(string id,string roleName);
}
using EmployeeTracing.Application.RequestDtos.Role;
using EmployeeTracing.Application.ServiceAbstractions;
using EmployeeTracing.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EmployeeTracing.Persistence.Services;

public class RoleService : IRoleService
{
    private readonly RoleManager<AppRole> _roleManager;

    public RoleService(RoleManager<AppRole> roleManager)
    {
        _roleManager = roleManager;
    }


    public IQueryable<RoleDto> GetAllRoles()
    {
        return _roleManager.Roles.Select(r=> new RoleDto { Id = r.Id, Name = r.Name }).AsQueryable();

    }

    public async Task<(string id, string name)> GetRoleById(string id)
    {
        var role=await _roleManager.GetRoleIdAsync(new AppRole { Id = id });
        return (id, role);
    }

    public async Task<bool> CreateRole(AppRole role)
    {
        IdentityResult result = await _roleManager.CreateAsync(role);
        return result.Succeeded;
    }

    public async Task<bool> DeleteRole(string id)
    {
        AppRole role = await _roleManager.FindByIdAsync(id);
        if (role == null)
            throw new Exception("Role not found");
        IdentityResult result = await _roleManager.DeleteAsync(role);
        return result.Succeeded;
    }

    public async Task<bool> UpdateRole(string id, string roleName)
    {
        AppRole role = await _roleManager.FindByIdAsync(id);
        if (role == null)
            throw new Exception("Role not found");
        role.Name = roleName;
        IdentityResult result = await _roleManager.UpdateAsync(role);
        return result.Succeeded;
    }

    
}
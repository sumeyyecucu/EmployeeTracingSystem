using EmployeeTracing.Application.Features.Queries.AuthorizationEndpoint.GetRolesToEndpoint;
using EmployeeTracing.Application.Repositories.EndpointRepo;
using EmployeeTracing.Application.Repositories.MenuRepo;
using EmployeeTracing.Application.ServiceAbstractions.Configurations;
using EmployeeTracing.Application.ServiceAbstractions.Token;
using EmployeeTracing.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeTracing.Persistence.Services;

public class AuthorizationEndpointService :  IAuthorizationEndpointService
{
    private readonly IApplicationService _applicationService;
    private readonly IEndpointReadRepo _endpointReadRepo;
    private readonly IMenuReadRepo _menuReadRepo;
    private readonly IMenuWriteRepo _menuWriteRepo;
    private readonly IEndpointWriteRepo _endpointWriteRepo;
    private readonly RoleManager<AppRole> _roleManager;
    

    public AuthorizationEndpointService(IApplicationService applicationService, 
        IEndpointReadRepo endpointReadRepo, 
        IMenuReadRepo menuReadRepo, 
        IMenuWriteRepo menuWriteRepo,
        IEndpointWriteRepo endpointWriteRepo, RoleManager<AppRole> roleManager)
    {
        _applicationService = applicationService;
        _endpointReadRepo = endpointReadRepo;
        _menuReadRepo = menuReadRepo;
        _menuWriteRepo = menuWriteRepo;
        _endpointWriteRepo = endpointWriteRepo;
        _roleManager = roleManager;
    }

    public async Task AssignRoleEndpointAsync(string[] roles, string menu, string code, Type type)
    {
        MenuEntity _menu = await _menuReadRepo.GetSingleAsync(m=> m.Name  == menu);
        if (_menu == null)
        {
            _menu = new()
            {
                Id = Guid.NewGuid(),
                Name = menu
            };
            await _menuWriteRepo.AddAsync(_menu);
            await _menuWriteRepo.SaveAsync();
        }

        EndpointEntity? endpoint = await _endpointReadRepo.Table.Include(e =>
            e.Menu).Include(e => e.Roles).FirstOrDefaultAsync(e => e.Code == code && e.Menu.Name == menu);
        if (endpoint == null)
        {
            var action = _applicationService.GetAuthorizeDefinitionEndpoint(type)
                .FirstOrDefault(m => m.Name == menu)?.Actions.FirstOrDefault(e =>e.Code == code);
            endpoint = new()
            {
                Code = action.Code,
                ActionType = action.ActionType,
                HttpType = action.HttpType,
                Definition = action.Definition,
                Id = Guid.NewGuid(),
                Menu = _menu,
            };
                
            await _endpointWriteRepo.AddAsync(endpoint);
            await _endpointWriteRepo.SaveAsync();
        }

        foreach (var role in endpoint.Roles)
        {
            endpoint.Roles.Remove(role);
        }

        var appRoles =  await  _roleManager.Roles.Where(r => roles.Contains(r.Name)).ToListAsync();
        foreach (var role in appRoles)
            endpoint.Roles.Add(role);
        await _endpointWriteRepo.SaveAsync();
    }

    public async Task<List<string>?> GetRolesToEndpointAsync(string menu,string code)
    {
        EndpointEntity? endpoint = await _endpointReadRepo.Table.Include(e => e.Menu).Include(e => e.Roles)
            .FirstOrDefaultAsync(e => e.Menu.Name==menu && e.Code == code);
        return  endpoint.Roles.Select(r => r.Name).ToList();
      
    }
}

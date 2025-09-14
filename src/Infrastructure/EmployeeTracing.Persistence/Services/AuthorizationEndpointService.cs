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

  public async Task AssignRoleEndpointAsync(
    string[] roles,
    string menu,
    string? permission,
    string? code,
    Type type)
{
    // 1) Menü garanti
    var menuEntity = await _menuReadRepo.GetSingleAsync(m => m.Name == menu);
    if (menuEntity == null)
    {
        menuEntity = new MenuEntity { Id = Guid.NewGuid(), Name = menu };
        await _menuWriteRepo.AddAsync(menuEntity);
        await _menuWriteRepo.SaveAsync();
    }

    // 2) Hedef endpoint’leri belirle
    List<EndpointEntity> targetEndpoints = new();

    if (!string.IsNullOrWhiteSpace(permission))
    {
        // GRUP MODU
        targetEndpoints = await _endpointReadRepo.Table
            .Include(e => e.Menu)
            .Include(e => e.Roles)
            .Where(e => e.Menu.Name == menu && e.Permission == permission)
            .ToListAsync();

        if (!targetEndpoints.Any())
        {
            var discovered = _applicationService.GetAuthorizeDefinitionEndpoint(type)
                .Where(d => d.Name == menu)
                .SelectMany(d => d.Actions)
                .Where(a => a.PermissionKey == permission)
                .ToList();

            foreach (var act in discovered)
            {
                var exists = await _endpointReadRepo.Table.AnyAsync(e => e.Code == act.Code && e.Menu.Name == menu);
                if (exists) continue;

                var ep = new EndpointEntity
                {
                    Id = Guid.NewGuid(),
                    Code = act.Code,
                    Permission = act.PermissionKey,
                    ActionType = act.ActionType,
                    HttpType = act.HttpType,
                    Definition = act.Definition,
                    Menu = menuEntity
                };
                await _endpointWriteRepo.AddAsync(ep);
            }
            await _endpointWriteRepo.SaveAsync();

            targetEndpoints = await _endpointReadRepo.Table
                .Include(e => e.Menu)
                .Include(e => e.Roles)
                .Where(e => e.Menu.Name == menu && e.Permission == permission)
                .ToListAsync();
        }
    }
    else
    {
        // TEK ENDPOINT MODU
        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException("permission boşsa 'code' dolu olmalı.");

        var endpoint = await _endpointReadRepo.Table
            .Include(e => e.Menu)
            .Include(e => e.Roles)
            .FirstOrDefaultAsync(e => e.Code == code && e.Menu.Name == menu);

        if (endpoint == null)
        {
            var action = _applicationService.GetAuthorizeDefinitionEndpoint(type)
                .FirstOrDefault(m => m.Name == menu)?
                .Actions.FirstOrDefault(a => a.Code == code);

            if (action == null)
                throw new InvalidOperationException($"Menu='{menu}' içinde Code='{code}' action bulunamadı.");

            endpoint = new EndpointEntity
            {
                Id = Guid.NewGuid(),
                Code = action.Code,
                Permission = action.PermissionKey,
                ActionType = action.ActionType,
                HttpType = action.HttpType,
                Definition = action.Definition,
                Menu = menuEntity
            };

            await _endpointWriteRepo.AddAsync(endpoint);
            await _endpointWriteRepo.SaveAsync();

            endpoint = await _endpointReadRepo.Table
                .Include(e => e.Menu)
                .Include(e => e.Roles)
                .FirstAsync(e => e.Code == code && e.Menu.Name == menu);
        }

        targetEndpoints = new List<EndpointEntity> { endpoint };
    }

    // 3) Rol isimlerini normalize et ve RoleManager'dan getir
    var roleNames = (roles ?? Array.Empty<string>())
        .Where(r => !string.IsNullOrWhiteSpace(r))
        .Select(r => r.Trim())
        .Distinct(StringComparer.OrdinalIgnoreCase)
        .ToList();

    var appRoles = await _roleManager.Roles
        .Where(r => roleNames.Contains(r.Name))
        .ToListAsync();

    // 4) “Sil ve ekle” (replace) stratejisi
    foreach (var ep in targetEndpoints)
    {
        // Tüm mevcut roller silinsin
        ep.Roles.Clear();

        // Yeni roller eklensin (liste boşsa hiç rol kalmaz)
        foreach (var r in appRoles)
            ep.Roles.Add(r);
    }

    await _endpointWriteRepo.SaveAsync();
}


        public async Task<List<string>?> GetRolesToEndpointAsync(string menu, string code)
        {
            EndpointEntity? endpoint = await _endpointReadRepo.Table.Include(e => e.Menu).Include(e => e.Roles)
                .FirstOrDefaultAsync(e => e.Menu.Name == menu && e.Code == code);
            return endpoint.Roles.Select(r => r.Name).ToList();

        }
    }

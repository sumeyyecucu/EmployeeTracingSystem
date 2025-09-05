using EmployeeTracing.Application.Repositories.DebitRepo;
using EmployeeTracing.Application.Repositories.DepartmentRepo;
using EmployeeTracing.Application.Repositories.DocumentRepo;
using EmployeeTracing.Application.Repositories.EmployeeRepo;
using EmployeeTracing.Application.Repositories.EndpointRepo;
using EmployeeTracing.Application.Repositories.InventoryRepo;
using EmployeeTracing.Application.Repositories.InventoryTypeRepo;
using EmployeeTracing.Application.Repositories.LeaveRepo;
using EmployeeTracing.Application.Repositories.MenuRepo;
using EmployeeTracing.Application.Repositories.PermissionGroupRepo;
using EmployeeTracing.Application.Repositories.PhotoRepo;
using EmployeeTracing.Application.Repositories.UserRepo;
using EmployeeTracing.Application.ServiceAbstractions;
using EmployeeTracing.Application.ServiceAbstractions.Token;
using EmployeeTracing.Domain.Entities;
using EmployeeTracing.Persistence.Context;
using EmployeeTracing.Persistence.Repositories.DebitRepo;
using EmployeeTracing.Persistence.Repositories.DepartmentRepo;
using EmployeeTracing.Persistence.Repositories.DocumentRepo;
using EmployeeTracing.Persistence.Repositories.EmployeeRepo;
using EmployeeTracing.Persistence.Repositories.EndpointRepo;
using EmployeeTracing.Persistence.Repositories.InventoryRepo;
using EmployeeTracing.Persistence.Repositories.InventoryTypeRepo;
using EmployeeTracing.Persistence.Repositories.LeaveRepo;
using EmployeeTracing.Persistence.Repositories.MenuRepo;
using EmployeeTracing.Persistence.Repositories.PermissionGroupRepo;
using EmployeeTracing.Persistence.Repositories.PhotoRepo;
using EmployeeTracing.Persistence.Repositories.UserRepo;
using EmployeeTracing.Persistence.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace EmployeeTracing.Persistence;

public static class ServiceRegistration
{
    public static void AddPersistenceServices(this IServiceCollection services)
    {
        services.AddDbContext<EmployeeTracingDbContext>(options =>
            options.UseNpgsql(
                Configuration.GetConnectionString));
        services.AddIdentity<AppUser,AppRole>(options =>
        {
            options.Password.RequireDigit = false;
            options.Password.RequireLowercase = false;
            options.Password.RequireNonAlphanumeric = false;
            options.Password.RequireUppercase = false;
            options.Password.RequiredLength = 3;
            options.Password.RequireNonAlphanumeric = false;
        }).AddEntityFrameworkStores<EmployeeTracingDbContext>();
        services.AddScoped<IDebitReadRepo,DebitReadRepo>();
        services.AddScoped<IDebitWriteRepo,DebitWriteRepo>();
        services.AddScoped<IEmployeeReadRepo,EmployeeReadRepo>();
        services.AddScoped<IEmployeeWriteRepo,EmployeeWriteRepo>();
        services.AddScoped<IInventoryReadRepo,InventoryReadRepo>();
        services.AddScoped<IInventoryWriteRepo,InventoryWriteRepo>();
        services.AddScoped<ILeaveReadRepo,LeaveReadRepo>();
        services.AddScoped<ILeaveWriteRepo,LeaveWriteRepo>();
        services.AddScoped<IPermissionGroupReadRepo,PermissionGroupReadRepo>();
        services.AddScoped<IPermissionGroupWriteRepo,PermissionGroupWriteRepo>();
        services.AddScoped<IDocumentReadRepo,DocumentReadRepo>();
        services.AddScoped<IDocumentWriteRepo,DocumentWriteRepo>();
        services.AddScoped<IPhotoReadRepo,PhotoReadRepo>();
        services.AddScoped<IPhotoWriteRepo,PhotoWriteRepo>();
        services.AddScoped<IDepartmentReadRepo,DepartmentReadRepo>();
        services.AddScoped<IDepartmentWriteRepo,DepartmentWriteRepo>();
        services.AddScoped<IInventoryTypeReadRepo, InventoryTypeReadRepo>();
        services.AddScoped<IInventoryTypeWriteRepo, InventoryTypeWriteRepo>();
        services.AddScoped<IMenuWriteRepo, MenuWriteRepo>();
        services.AddScoped<IMenuReadRepo, MenuReadRepo>();
        services.AddScoped<IEndpointReadRepo,EndpointReadRepo>();
        services.AddScoped<IEndpointWriteRepo,EndpointWriteRepo>();
        
        
        services.AddScoped<IUserServices, UserServices>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IRoleService, RoleService>();
        services.AddScoped<IAuthorizationEndpointService, AuthorizationEndpointService>();



    }
}
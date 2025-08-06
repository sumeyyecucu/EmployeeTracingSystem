using EmployeeTracing.Application.Repositories.DebitRepo;
using EmployeeTracing.Application.Repositories.DocumentRepo;
using EmployeeTracing.Application.Repositories.EmployeeRepo;
using EmployeeTracing.Application.Repositories.InventoryRepo;
using EmployeeTracing.Application.Repositories.LeaveRepo;
using EmployeeTracing.Application.Repositories.PermissionGroupRepo;
using EmployeeTracing.Application.Repositories.PhotoRepo;
using EmployeeTracing.Application.Repositories.UserRepo;
using EmployeeTracing.Persistence.Context;
using EmployeeTracing.Persistence.Repositories.DebitRepo;
using EmployeeTracing.Persistence.Repositories.DocumentRepo;
using EmployeeTracing.Persistence.Repositories.EmployeeRepo;
using EmployeeTracing.Persistence.Repositories.InventoryRepo;
using EmployeeTracing.Persistence.Repositories.LeaveRepo;
using EmployeeTracing.Persistence.Repositories.PermissionGroupRepo;
using EmployeeTracing.Persistence.Repositories.PhotoRepo;
using EmployeeTracing.Persistence.Repositories.UserRepo;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace EmployeeTracing.Persistence;

public static class ServiceRegistration
{
    public static void AddPersistenceServices(this IServiceCollection services)
    {
        services.AddDbContext<EmployeeTracingDbContext>(options =>
            options.UseNpgsql(
                Configuration.GetConnectionString),ServiceLifetime.Singleton);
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
        services.AddScoped<IUserReadRepo,UserReadRepo>();
        services.AddScoped<IUserWriteRepo,UserWriteRepo>();
        services.AddScoped<IDocumentReadRepo,DocumentReadRepo>();
        services.AddScoped<IDocumentWriteRepo,DocumentWriteRepo>();
        services.AddScoped<IPhotoReadRepo,PhotoReadRepo>();
        services.AddScoped<IPhotoWriteRepo,PhotoWriteRepo>();
        


    }
}
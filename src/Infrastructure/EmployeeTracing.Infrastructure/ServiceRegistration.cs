using EmployeeTracing.Application.ServiceAbstractions;
using EmployeeTracing.Application.ServiceAbstractions.Configurations;
using EmployeeTracing.Application.ServiceAbstractions.Token;
using EmployeeTracing.Domain.Entities;
using EmployeeTracing.Infrastructure.Services;
using EmployeeTracing.Infrastructure.Services.Configurations;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace EmployeeTracing.Infrastructure;

public static class ServiceRegistration
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
    {
        services.AddScoped<IUploadService, UploadService>();
        services.AddScoped<ITokenHandler, TokenHandler>();
        services.AddScoped<IApplicationService, ApplicationService>();
        services.AddScoped<IUserClaimsPrincipalFactory<AppUser>, AppClaimsPrincipalFactory>();
        return services;
    }
}

using EmployeeTracing.Application.ServiceAbstractions;
using EmployeeTracing.Application.ServiceAbstractions.Token;
using EmployeeTracing.Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;

namespace EmployeeTracing.Infrastructure;

public static class ServiceRegistration
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
    {
        services.AddScoped<IUploadService, UploadService>();
        services.AddScoped<ITokenHandler, TokenHandler>();

        return services;
    }
}

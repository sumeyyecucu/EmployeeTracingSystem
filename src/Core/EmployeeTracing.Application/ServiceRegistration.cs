using System.Reflection;
using EmployeeTracing.Application.Behaviors;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace EmployeeTracing.Application;

public static class ServiceRegistration
{
    public static void AddApplicationServices(this IServiceCollection collection)
    {
        collection.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(typeof(ServiceRegistration).Assembly);
        });
        collection.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        // Validation Behavior (tüm CQRS isteklerinde otomatik çalışır)
        collection.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

       

    }
    
}
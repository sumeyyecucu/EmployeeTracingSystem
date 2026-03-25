namespace EmployeeTracing.Application.ServiceAbstractions;

public interface IIdentityService
{
    Task SeedAdminAsync(IServiceProvider sp);
}
using EmployeeTracing.Application.Dtos.Configuration;

namespace EmployeeTracing.Application.ServiceAbstractions.Configurations;

public interface IApplicationService
{
    List<MenuDto> GetAuthorizeDefinitionEndpoint(Type type);
}
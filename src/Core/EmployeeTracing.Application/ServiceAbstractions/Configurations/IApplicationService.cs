using EmployeeTracing.Application.RequestDtos.Configuration;

namespace EmployeeTracing.Application.ServiceAbstractions.Configurations;

public interface IApplicationService
{
    List<MenuDto> GetAuthorizeDefinitionEndpoint(Type type);
}
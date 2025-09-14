using System.Reflection;
using EmployeeTracing.Application.Attributes;
using EmployeeTracing.Application.Dtos.Configuration;
using EmployeeTracing.Application.ServiceAbstractions.Configurations;
using EmployeeTracing.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;

namespace EmployeeTracing.Infrastructure.Services.Configurations;

public class ApplicationService : IApplicationService
{
    public List<MenuDto> GetAuthorizeDefinitionEndpoint(Type type)
    {
        var assembly = Assembly.GetAssembly(type);
        var controllers = assembly?.GetTypes().Where(t => typeof(Controller).IsAssignableFrom(t)) ??
                          Enumerable.Empty<Type>();

        var menus = new List<MenuDto>();

        foreach (var controller in controllers)
        {
            var actions = controller.GetMethods()
                .Where(m => m.IsDefined(typeof(AuthorizeDefinitionAttribute)));
            foreach (var action in actions)
            {
                var attributes = action.GetCustomAttributes(true);
                MenuDto menu = new MenuDto();
                var auth = attributes.FirstOrDefault(a => a.GetType() == typeof(AuthorizeDefinitionAttribute)) as
                    AuthorizeDefinitionAttribute;
                if (!menus.Any(m => m.Name == auth.Menu))
                {
                    menu = new() { Name = auth.Menu };
                    menus.Add(menu);
                }
                else
                    menu = menus.FirstOrDefault(m => m.Name == auth.Menu);

                ActionDto actionDto = new ActionDto()
                {
                    ActionType = Enum.GetName(typeof(ActionType), auth.Action),
                    Definition = auth.Definition,
                    PermissionKey = auth.PermissionKey,
                };
                var httpAttribute =
                    attributes.FirstOrDefault(a => a.GetType().IsAssignableTo(typeof(HttpMethodAttribute)))
                        as HttpMethodAttribute;
                if (httpAttribute != null)
                    actionDto.HttpType = httpAttribute.HttpMethods.First();
                else
                    actionDto.HttpType = HttpMethods.Get;
                actionDto.Code = $"{actionDto.HttpType}.{actionDto.ActionType}.{actionDto.Definition.Replace(" ", "")}";
                menu.Actions.Add(actionDto);
            }
        }

        return menus;
    }
}


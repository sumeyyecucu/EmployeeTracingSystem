using System.Reflection;
using System.Security.Claims;
using EmployeeTracing.Application.Attributes;
using EmployeeTracing.Application.ServiceAbstractions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Routing;

namespace EmployeeTracing.MVC.Filters;

public class RolePermissionFilter : IAsyncActionFilter
{
    private readonly IUserServices _userServices;

    public RolePermissionFilter(IUserServices userServices)
    {
        _userServices = userServices;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        if (context.ActionDescriptor.EndpointMetadata.OfType<AllowAnonymousAttribute>().Any())
        {
            await next();
            return;
        }
        
        var user = context.HttpContext.User;

        // 2) Admin rolü → her şeye yetkili (erken çıkış)
        if (user?.Identity?.IsAuthenticated == true && user.IsInRole("Admin"))
        {
            await next();
            return;
        }
        var userId = context.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!string.IsNullOrEmpty(userId))
        {
            var descriptor = context.ActionDescriptor as ControllerActionDescriptor;
            var attribute = descriptor.MethodInfo.GetCustomAttribute(typeof(AuthorizeDefinitionAttribute)) as
                AuthorizeDefinitionAttribute;
            if (attribute is null)
            {
                await next();
                return;
            }
            var httpAttribute =
                descriptor.MethodInfo.GetCustomAttribute(typeof(HttpMethodAttribute)) as HttpMethodAttribute;
            var code =
                $"{(httpAttribute != null? httpAttribute.HttpMethods.First() : HttpMethods.Get)}.{attribute.Action}.{attribute.Definition.Replace(" ", "")}";
            var hasRole = await _userServices.HasRolePermissionToEndpointAsync(userId, code);
            if (!hasRole)
                context.Result = new RedirectToActionResult("AccessDenied", "Account", null); 
            else
            {
                await next();
            }
        }
        else 
        {
                await next();
        }
    }
    }


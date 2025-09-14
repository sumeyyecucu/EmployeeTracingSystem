using EmployeeTracing.Domain.Enums;

namespace EmployeeTracing.Application.Attributes;

public class AuthorizeDefinitionAttribute : Attribute
{
    public string Menu { get; set; }
    public string Definition { get; set; }
    public ActionType Action { get; set; }
    public string PermissionKey { get; set; } 
}
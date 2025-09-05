using EmployeeTracing.Domain.Enums;

namespace EmployeeTracing.Application.RequestDtos.Configuration;

public class ActionDto
{
    public string ActionType { get; set; }
    public string Code { get; set; }
    public string HttpType { get; set; }
    public string Definition { get; set; }
}
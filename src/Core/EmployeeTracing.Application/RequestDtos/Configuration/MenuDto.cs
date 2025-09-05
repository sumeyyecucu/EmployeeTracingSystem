using EmployeeTracing.Domain.Enums;

namespace EmployeeTracing.Application.RequestDtos.Configuration;

public class MenuDto
{
    public string Name { get; set; }
    public List<ActionDto> Actions { get; set; } =  new List<ActionDto>();
}
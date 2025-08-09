using EmployeeTracing.Domain.Enums;
using MediatR;

namespace EmployeeTracing.Application.Features.Employee.Commands.CreateEmployee;

public class CreateEmployeeCommandRequest : IRequest<CreateEmployeeCommandResponse>
{
    
    public string NameSurname { get; set; }
    public string? Email { get; set; }
    public string Phone { get; set; }
    public string? Address { get; set; }
    public Title Title { get; set; }
    public DateTime? HireDate { get;  set; }
    public DateTime? TerminationDate { get;set; }
    public bool IsStudent {get; set;}
    public string? University { get; set; }
    public string? Major { get; set; }
    public Guid DepartmentId { get; set; }
    
}
using EmployeeTracing.Application.Features.Employee.Commands.CreateEmployee;
using EmployeeTracing.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EmployeeTracing.Application.Features.Commands.Employee.CreateEmployee;

public class CreateEmployeeCommandRequest : IRequest<CreateEmployeeCommandResponse>
{   
    public Guid Id { get; set; }
    public string NameSurname { get; set; }
    public string? Email { get; set; }
    public string Phone { get; set; }
    public string? Address { get; set; }
    public Title? Title { get; set; }
    public DateTime? HireDate { get;  set; }
    public DateTime? TerminationDate { get;set; }
    public bool IsStudent {get; set;}
    public bool IsStillWorking {get; set;}
    public string? University { get; set; }
    public string? Major { get; set; }
    public string? Grade { get; set; }
    public DateTime? GraduationDate { get;set; }
    public Guid? DepartmentId { get; set; }
    
    
}
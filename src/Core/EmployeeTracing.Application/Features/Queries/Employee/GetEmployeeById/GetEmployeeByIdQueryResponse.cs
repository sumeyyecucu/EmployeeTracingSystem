using System.ComponentModel.DataAnnotations.Schema;
using EmployeeTracing.Application.Features.Commands.Employee.UpdateEmployee;
using EmployeeTracing.Domain.Entities.LookupEntities;
using EmployeeTracing.Domain.Enums;

namespace EmployeeTracing.Application.Features.Queries.Employee.GetEmployeeById;

public class GetEmployeeByIdQueryResponse
{
    public Guid Id { get; set; }
    public string? NameSurname { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? DepartmentName { get; set; }
    public Guid DepartmentId { get; set; }
    public string? Address { get; set; }
    public Title? Title { get; set; }
    [Column(TypeName = "date")]
    public DateTime? HireDate { get; set; }
    [Column(TypeName = "date")]
    public DateTime? TerminationDate { get; set; }
    public bool IsStillWorking { get; set; }
    public bool IsStudent {get; set;}
    public string? University { get; set; }
    public string? Major { get; set; }
    public string? Grade { get; set; }
    public DateTime? GraduationDate { get; set; }
    public List<DocumentDto> Documents { get;  set; } =  new List<DocumentDto>();
}
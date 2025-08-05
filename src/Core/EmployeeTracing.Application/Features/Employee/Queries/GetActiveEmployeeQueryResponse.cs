using EmployeeTracing.Domain.Enums;

namespace EmployeeTracing.Application.Features.Employee.Queries;

public class GetActiveEmployeeQueryResponse
{
    public string? Address { get;  set; }
    public Title Title { get;  set; }
    public DateTime? HireDate { get;  set; }
    public DateTime? TerminationDate { get; set; }
    public bool IsStudent {get;  set;}
    public string? University { get;  set; }
    public string? Major { get;  set; }
}
using EmployeeTracing.Domain.Enums;

namespace EmployeeTracing.Application.Features.Queries.Employee.GetActiveEmployee;

public class GetActiveEmployeeQueryResponse
{
    public string? NameSurname { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public string? DepartmentName { get; set; }
    public Title Title { get; set; }
    public DateTime? HireDate { get; set; }
    public DateTime? TerminationDate { get; set; }
    public bool IsStudent { get; set; }
    public string? University { get; set; }
    public string? Major { get; set; }
    public DateTime? GraduationDate { get; set; }
}
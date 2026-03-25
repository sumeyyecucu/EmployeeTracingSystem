using EmployeeTracing.Domain.Enums;

namespace EmployeeTracing.Application.Features.Queries.Employee.GetActiveEmployee;

public class GetEmployeeByStatusQueryResponse
{
    public Guid Id { get; set; } 
    public string? NameSurname { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public string? DepartmentName { get; set; }
    public Title? Title { get; set; }
 
}
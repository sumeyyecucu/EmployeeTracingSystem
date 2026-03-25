namespace EmployeeTracing.Application.RequestDtos.User;

public class GetUser
{
    public string? Id { get; set; }
    public string? Name { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public Guid? DepartmentId { get; set; }
    public string? DepartmentName { get; set; }
}
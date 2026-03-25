namespace EmployeeTracing.Application.Features.Queries.AppUser.GetUserById;

public class GetUserByIdQueryResponse
{
    public string? Id { get; set; }
    public string? Name { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public Guid? DepartmentId { get; set; }
    public string? DepartmentName { get; set; }
    
}
namespace EmployeeTracing.Application.Dtos.User.Update;

public class UpdateUser
{
    public string? Id { get; set; }
    public string? NameSurname { get; set; }
    public string? UserName { get; set; }
    public string? Email {get; set;}
    public string? PhoneNumber { get; set; }
    
    public Guid? DepartmentId { get; set; }
}
namespace EmployeeTracing.Application.Dtos.User.Get;

public class ListUser
{
    public string? Id {get; set;}
    public string? PhoneNumber {get; set;}
    public string? NameSurname {get; set;}
    public string? Email {get; set;}
    public Guid? DepartmentId {get; set;}
    public string? DepartmentName {get; set;}
}
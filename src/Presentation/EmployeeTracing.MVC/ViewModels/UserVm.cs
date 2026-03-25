namespace EmployeeTracing.MVC.ViewModels;

public class UserVm
{
 
    public string? Id { get; set; }   
    public string? NameSurname { get; set; }
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    public Guid? DepartmentId { get; set; }

    
    public string? Password { get; set; }
    public string? ConfirmPassword { get; set; }
    }


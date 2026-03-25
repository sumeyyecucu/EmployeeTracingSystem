using MediatR;

namespace EmployeeTracing.Application.Features.Commands.AppUser.UpdateUser;

public class UpdateUserCommandRequest : IRequest<UpdateUserCommandResponse>
{
   
    public string? Id { get; set; }
    public string? NameSurname { get; set; }
    public string? UserName { get; set; }
    public string? Email {get; set;}
    public string? PhoneNumber { get; set; }
    
    public Guid? DepartmentId { get; set; }
    
}
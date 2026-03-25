using MediatR;

namespace EmployeeTracing.Application.Features.Commands.AppUser.DeleteUser;

public class DeleteUserCommandRequest : IRequest
{
  public string UserId { get; set; }   
}
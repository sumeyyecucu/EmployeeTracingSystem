using MediatR;

namespace EmployeeTracing.Application.Features.Commands.Account.LoginUser;

public class LoginUserCommandRequest : IRequest<LoginUserCommandResponse>
{
    public string UserNameOrEmail { get; set; }
    public string Password { get; set; }
}
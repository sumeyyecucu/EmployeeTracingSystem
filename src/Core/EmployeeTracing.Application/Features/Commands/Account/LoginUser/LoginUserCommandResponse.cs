using EmployeeTracing.Application.Dtos.Token;


namespace EmployeeTracing.Application.Features.Commands.Account.LoginUser;

public class LoginUserCommandResponse
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; }
    public TokenDto Token { get; set; }
}
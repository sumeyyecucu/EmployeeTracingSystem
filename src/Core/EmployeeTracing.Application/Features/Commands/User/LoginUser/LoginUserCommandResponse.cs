using EmployeeTracing.Application.RequestDtos.Token;

namespace EmployeeTracing.Application.Features.Commands.User.LoginUser;

public class LoginUserCommandResponse
{
   
}
public class LoginUserCommandSuccessResponse :  LoginUserCommandResponse
{
   public TokenDto Token {get;set;}
}

public class LoginUserCommandFailureResponse : LoginUserCommandResponse
{
    public string Message {get;set;}
}
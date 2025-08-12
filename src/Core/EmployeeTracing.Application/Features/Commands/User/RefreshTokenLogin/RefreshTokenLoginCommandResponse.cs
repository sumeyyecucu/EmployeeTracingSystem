using EmployeeTracing.Application.RequestDtos.Token;

namespace EmployeeTracing.Application.Features.Commands.User.RefreshTokenLogin;

public class RefreshTokenLoginCommandResponse
{
    public TokenDto Token { get; set; }
}
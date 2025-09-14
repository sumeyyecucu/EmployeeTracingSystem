using EmployeeTracing.Application.Dtos.Token;

namespace EmployeeTracing.Application.Features.Commands.Account.RefreshTokenLogin;

public class RefreshTokenLoginCommandResponse
{
    public TokenDto Token { get; set; }
}
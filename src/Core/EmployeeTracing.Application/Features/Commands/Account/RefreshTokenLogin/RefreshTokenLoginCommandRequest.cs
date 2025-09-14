using MediatR;

namespace EmployeeTracing.Application.Features.Commands.Account.RefreshTokenLogin;

public class RefreshTokenLoginCommandRequest : IRequest<RefreshTokenLoginCommandResponse>
{
    public string RefreshToken { get; set; }
    
}
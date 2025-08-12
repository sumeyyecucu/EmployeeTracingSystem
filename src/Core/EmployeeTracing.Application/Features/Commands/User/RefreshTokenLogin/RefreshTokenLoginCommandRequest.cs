using MediatR;

namespace EmployeeTracing.Application.Features.Commands.User.RefreshTokenLogin;

public class RefreshTokenLoginCommandRequest : IRequest<RefreshTokenLoginCommandResponse>
{
    public string RefreshToken { get; set; }
    
}
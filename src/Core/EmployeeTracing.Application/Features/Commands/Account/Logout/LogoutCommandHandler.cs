using EmployeeTracing.Application.ServiceAbstractions;
using MediatR;

namespace EmployeeTracing.Application.Features.Commands.Account.Logout;

public class LogoutCommandHandler : IRequestHandler<LogoutCommandRequest>
{
    private readonly IAuthService _authService;

    public LogoutCommandHandler(IAuthService authService)
    {
        _authService = authService;
    }

    public async Task Handle(LogoutCommandRequest request, CancellationToken cancellationToken)
    {
         await _authService.LogoutAsync();
       
    }
}
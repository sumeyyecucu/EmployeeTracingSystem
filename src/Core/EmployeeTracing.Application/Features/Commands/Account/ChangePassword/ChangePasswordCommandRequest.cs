using MediatR;

namespace EmployeeTracing.Application.Features.Commands.Account.ChangePassword;

public class ChangePasswordCommandRequest : IRequest<ChangePasswordCommandResponse>
{
    public string? UserId { get; set; }
    public string? OldPassword { get; set; }
    public string? NewPassword { get; set; }
}
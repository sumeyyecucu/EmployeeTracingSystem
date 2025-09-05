using MediatR;

namespace EmployeeTracing.Application.Features.Commands.User.AssignRoleToUser;

public class AssignRoleToUserCommandRequest : IRequest<Unit>
{
    public string? UserId { get; set; }
    public string[]? Roles { get; set; }
}
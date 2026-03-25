using MediatR;

namespace EmployeeTracing.Application.Features.Commands.Role.DeleteRole;

public class DeleteRoleCommandRequest : IRequest<Unit>
{
    public string Id { get; set; }
}
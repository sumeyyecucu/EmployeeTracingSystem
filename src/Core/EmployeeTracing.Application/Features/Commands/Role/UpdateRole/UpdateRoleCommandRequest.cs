using MediatR;

namespace EmployeeTracing.Application.Features.Commands.Role.UpdateRole;

public class UpdateRoleCommandRequest : IRequest<Unit>
{
    public string Id { get; set; }
    public string Name { get; set; }
}
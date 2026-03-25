using MediatR;

namespace EmployeeTracing.Application.Features.Commands.InventoryType.CreateInventoryType;

public class CreateInventoryTypeCommandRequest : IRequest<CreateInventoryTypeCommandResponse>
{
    public string Name { get; set; }
}
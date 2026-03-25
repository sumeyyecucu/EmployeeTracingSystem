using MediatR;

namespace EmployeeTracing.Application.Features.Commands.InventoryType.DeleteInventoryType;

public class DeleteInventoryTypeCommandRequest : IRequest
{
    public Guid InventoryTypeId { get; set; }
}
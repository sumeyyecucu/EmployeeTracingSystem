using EmployeeTracing.Domain.Entities;
using MediatR;

namespace EmployeeTracing.Application.Features.Inventory.Commands.CreateInventory;

public class CreateInventoryCommandRequest : IRequest<CreateInventoryCommandResponse>
{
    public string? Brand { get; set; }
    public string? Model { get; set; }
    public int SerialNumber { get; set; }
    public State State { get; set; }
    public Guid InventoryTypeId { get; set; }
}
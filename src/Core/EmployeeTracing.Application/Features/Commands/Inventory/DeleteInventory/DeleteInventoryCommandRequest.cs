using MediatR;

namespace EmployeeTracing.Application.Features.Commands.Inventory.DeleteInventory;

public class DeleteInventoryCommandRequest : IRequest
{
    public Guid Id { get; set; }
   
    
}
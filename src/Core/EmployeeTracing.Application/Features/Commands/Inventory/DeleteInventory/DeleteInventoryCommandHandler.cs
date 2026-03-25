using EmployeeTracing.Application.Repositories.InventoryRepo;
using MediatR;

namespace EmployeeTracing.Application.Features.Commands.Inventory.DeleteInventory;

public class DeleteInventoryCommandHandler : IRequestHandler<DeleteInventoryCommandRequest>
{
    private readonly IInventoryWriteRepo _inventoryWriteRepo;

    public DeleteInventoryCommandHandler(IInventoryWriteRepo inventoryWriteRepo)
    {
        _inventoryWriteRepo = inventoryWriteRepo;
    }

    public async Task Handle(DeleteInventoryCommandRequest request, CancellationToken cancellationToken)
    {
        
        var removed = await _inventoryWriteRepo.RemoveAsync(request.Id);
        await _inventoryWriteRepo.SaveAsync();
        

    }
}
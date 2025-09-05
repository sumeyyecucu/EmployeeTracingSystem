using EmployeeTracing.Application.Repositories.InventoryTypeRepo;
using System.Collections.Generic;
using MediatR;

namespace EmployeeTracing.Application.Features.Commands.InventoryType.DeleteInventoryType;

public class DeleteInventoryTypeCommandHandler : IRequestHandler<DeleteInventoryTypeCommandRequest>
{
    private readonly IInventoryTypeWriteRepo _inventoryTypeWriteRepo;
    public DeleteInventoryTypeCommandHandler(IInventoryTypeWriteRepo inventoryTypeWriteRepo)
    {
        _inventoryTypeWriteRepo = inventoryTypeWriteRepo;
    }

    public async Task Handle(DeleteInventoryTypeCommandRequest request, CancellationToken cancellationToken)
    {
        await _inventoryTypeWriteRepo.RemoveAsync(request.InventoryTypeId);
        await _inventoryTypeWriteRepo.SaveAsync();
    
    }
}
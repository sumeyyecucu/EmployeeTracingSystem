using EmployeeTracing.Application.Repositories.InventoryRepo;
using EmployeeTracing.Domain.Entities;
using MediatR;

namespace EmployeeTracing.Application.Features.Inventory.Commands.CreateInventory;

public class CreateInventoryCommandHandler : IRequestHandler<CreateInventoryCommandRequest,CreateInventoryCommandResponse>
{
    private readonly IInventoryWriteRepo _inventoryWriteRepo;

    public CreateInventoryCommandHandler(IInventoryWriteRepo inventoryWriteRepo)
    {
        _inventoryWriteRepo = inventoryWriteRepo;
    }

    public async Task<CreateInventoryCommandResponse> Handle(CreateInventoryCommandRequest request, CancellationToken cancellationToken)
    {
        var inventory = InventoryEntity.Create(
            Guid.NewGuid(),
            request.Brand,
            request.Model,
            request.SerialNumber,
            request.State,
            request.InventoryTypeId);
        await _inventoryWriteRepo.AddAsync(inventory);
        await _inventoryWriteRepo.SaveAsync();
        return new CreateInventoryCommandResponse()
        {
            Success = true
        };
    }
}
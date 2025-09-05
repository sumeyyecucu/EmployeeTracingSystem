using EmployeeTracing.Application.Repositories.InventoryRepo;
using EmployeeTracing.Application.Repositories.PhotoRepo;
using EmployeeTracing.Application.ServiceAbstractions;
using EmployeeTracing.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeTracing.Application.Features.Commands.Inventory.CreateInventory;

public class CreateInventoryCommandHandler : IRequestHandler<CreateInventoryCommandRequest, CreateInventoryCommandResponse>
{
    private readonly IInventoryWriteRepo _inventoryWriteRepo;
    private readonly IPhotoReadRepo  _photoReadRepo;

    public CreateInventoryCommandHandler(IInventoryWriteRepo inventoryWriteRepo, IPhotoReadRepo photoReadRepo)
    {
        _inventoryWriteRepo = inventoryWriteRepo;
        _photoReadRepo = photoReadRepo;
    }


    public async Task<CreateInventoryCommandResponse> Handle(CreateInventoryCommandRequest request, 
        CancellationToken cancellationToken)
    {
        var id = request.Id == Guid.Empty ? Guid.NewGuid() : request.Id;

        var inventory = InventoryEntity.Create(
            id,
            request.Brand,
            request.Model,
            request.SerialNumber,
            request.State,
            request.InventoryTypeId
        );
        
        await _inventoryWriteRepo.AddAsync(inventory);
        await _inventoryWriteRepo.SaveAsync();
        return new CreateInventoryCommandResponse()
        {
            InventoryId = id
        };
    }
}
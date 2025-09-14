using EmployeeTracing.Application.Exceptions;
using EmployeeTracing.Application.Repositories.InventoryRepo;
using EmployeeTracing.Application.Repositories.PhotoRepo;
using EmployeeTracing.Application.ServiceAbstractions;
using EmployeeTracing.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeTracing.Application.Features.Commands.Inventory.CreateInventory;

public class CreateInventoryCommandHandler : IRequestHandler<CreateInventoryCommandRequest, CreateInventoryCommandResponse>
{
    private readonly IInventoryWriteRepo _inventoryWriteRepo;
    private readonly IInventoryReadRepo _inventoryReadRepo;
    private readonly IPhotoReadRepo  _photoReadRepo;

    public CreateInventoryCommandHandler(IInventoryWriteRepo inventoryWriteRepo, IPhotoReadRepo photoReadRepo, IInventoryReadRepo inventoryReadRepo)
    {
        _inventoryWriteRepo = inventoryWriteRepo;
        _photoReadRepo = photoReadRepo;
        _inventoryReadRepo = inventoryReadRepo;
    }


    public async Task<CreateInventoryCommandResponse> Handle(CreateInventoryCommandRequest request, 
        CancellationToken cancellationToken)
    {
        var inventories =await  _inventoryReadRepo.GetAll().ToListAsync();
        foreach (var inventory in inventories)
        {
            if(inventory.SerialNumber == request.SerialNumber)
                throw new DuplicateException("This serial number is already created");
        }
        var id = request.Id == Guid.Empty ? Guid.NewGuid() : request.Id;

        var entity = InventoryEntity.Create(
            id,
            request.Brand,
            request.Model,
            request.SerialNumber,
            request.State,
            request.InventoryTypeId
        );
        
        await _inventoryWriteRepo.AddAsync(entity);
        await _inventoryWriteRepo.SaveAsync();
        return new CreateInventoryCommandResponse()
        {
            InventoryId = id
        };
    }
}
using EmployeeTracing.Application.Repositories.InventoryTypeRepo;
using EmployeeTracing.Domain.Entities.LookupEntities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EmployeeTracing.Application.Features.Commands.InventoryType.CreateInventoryType;

public class CreateInventoryTypeCommandHandler : IRequestHandler<CreateInventoryTypeCommandRequest, CreateInventoryTypeCommandResponse>
{
    private readonly IInventoryTypeWriteRepo _inventoryTypeWriteRepo;
    private readonly IInventoryTypeReadRepo _inventoryTypeReadRepo;

    public CreateInventoryTypeCommandHandler(IInventoryTypeWriteRepo inventoryTypeWriteRepo, IInventoryTypeReadRepo inventoryTypeReadRepo)
    {
        _inventoryTypeWriteRepo = inventoryTypeWriteRepo;
        _inventoryTypeReadRepo = inventoryTypeReadRepo;
    }

    public async Task<CreateInventoryTypeCommandResponse> Handle(CreateInventoryTypeCommandRequest request, CancellationToken cancellationToken)
    {
        var input = request.Name?.Trim();
        if (string.IsNullOrWhiteSpace(input))
            throw new ArgumentException("Name is required.", nameof(request.Name));
        
        var normalized = input.ToLowerInvariant();
        
        var exists = await _inventoryTypeReadRepo.GetAll()
            .AsNoTracking()
            .AnyAsync(e => e.NormalizedName == normalized, cancellationToken);

        if (exists)
            throw new InvalidOperationException("Inventory type with the same name already exists."); 
        
        InventoryTypeEntity entity = InventoryTypeEntity.Create(Guid.NewGuid(),request.Name); 
        await _inventoryTypeWriteRepo.AddAsync(entity); 
        await _inventoryTypeWriteRepo.SaveAsync();
        return  new CreateInventoryTypeCommandResponse()
         {
             Id = entity.Id,
             Name = entity.Name
         };
     
    }
}
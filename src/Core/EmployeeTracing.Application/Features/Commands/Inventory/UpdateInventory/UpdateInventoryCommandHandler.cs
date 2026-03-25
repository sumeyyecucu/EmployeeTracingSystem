using EmployeeTracing.Application.Repositories.InventoryRepo;
using EmployeeTracing.Application.Repositories.PhotoRepo;
using EmployeeTracing.Application.ServiceAbstractions;
using EmployeeTracing.Domain.Entities;
using EmployeeTracing.Domain.Entities.LookupEntities;
using MediatR;
using Microsoft.AspNetCore.Hosting;

namespace EmployeeTracing.Application.Features.Commands.Inventory.UpdateInventory;

public class UpdateInventoryCommandHandler  : IRequestHandler<UpdateInventoryCommandRequest,UpdateInventoryCommandResponse>
{
    private readonly IInventoryReadRepo _inventoryReadRepo;
    private readonly IInventoryWriteRepo _inventoryWriteRepo;
    private readonly IPhotoWriteRepo _photoWriteRepo;
    private readonly IPhotoReadRepo _photoReadRepo;
    

    public UpdateInventoryCommandHandler(IInventoryReadRepo inventoryReadRepo, IInventoryWriteRepo inventoryWriteRepo, IPhotoWriteRepo photoWriteRepo, IPhotoReadRepo photoReadRepo)
    {
        _inventoryReadRepo = inventoryReadRepo;
        _inventoryWriteRepo = inventoryWriteRepo;
        _photoWriteRepo = photoWriteRepo;
        _photoReadRepo = photoReadRepo;
       
    }

    public async Task<UpdateInventoryCommandResponse> Handle(UpdateInventoryCommandRequest request, CancellationToken cancellationToken)
    {
        var entity = await _inventoryReadRepo.GetWithIncludesAsync(request.Id);
        if (entity == null)
        {
            throw new NullReferenceException("Entity not found");
        }
        entity.Update(request.Brand,request.Model,request.SerialNumber,request.State,request.InventoryTypeId);
        if (request.DeletedPhotoIds is { Count: > 0 } && entity.Photos is not null)
        {
            var toRemove = entity.Photos
                .Where(p => request.DeletedPhotoIds.Contains(p.Id))
                .ToList();

            // (Opsiyonel) fiziksel dosyayı da sil
            foreach (var p in toRemove)
            {
                if (!string.IsNullOrWhiteSpace(p.Path) && System.IO.File.Exists(p.Path))
                    System.IO.File.Delete(p.Path);

                // navigasyon koleksiyonundan çıkar
                entity.Photos.Remove(p);
            }

            // DB'den sil
            _photoWriteRepo.RemoveRange(toRemove);
        }

        _inventoryWriteRepo.Update(entity);
        await _inventoryWriteRepo.SaveAsync();
        return new UpdateInventoryCommandResponse()
        {
            InventoryId = entity.Id
        };

    }
}
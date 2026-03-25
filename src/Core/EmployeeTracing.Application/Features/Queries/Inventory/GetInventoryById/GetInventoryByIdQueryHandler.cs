using EmployeeTracing.Application.Features.Commands.Inventory.UpdateInventory;
using EmployeeTracing.Application.Repositories.InventoryRepo;
using EmployeeTracing.Domain.Entities;
using MediatR;

namespace EmployeeTracing.Application.Features.Queries.Inventory.GetInventoryById;

public class GetInventoryByIdQueryHandler : IRequestHandler<GetInventoryByIdQueryRequest, GetInventoryByIdQueryResponse>
{
    private readonly IInventoryReadRepo _ınventoryReadRepo;

    public GetInventoryByIdQueryHandler(IInventoryReadRepo ınventoryReadRepo)
    {
        _ınventoryReadRepo = ınventoryReadRepo;
    }

    public async Task<GetInventoryByIdQueryResponse> Handle(GetInventoryByIdQueryRequest request,
        CancellationToken cancellationToken)
    {
        InventoryEntity inventoryEntity = await _ınventoryReadRepo.GetWithIncludesAsync(request.Id);
        
        if (inventoryEntity == null)
        {
            throw new ArgumentException($"Envanter bulunamadı. ID: {request.Id}");
        }
        
        GetInventoryByIdQueryResponse response = new()
        {
            Id = inventoryEntity.Id,
            Brand = inventoryEntity.Brand,
            Model = inventoryEntity.Model,
            SerialNumber = inventoryEntity.SerialNumber,
            PhotoDtos =  inventoryEntity.Photos?.Select(e=> new InventoryPhotoDto
            {
                Id = e.Id,
                Url = e.Path,
            }).ToList(),
            State = inventoryEntity.State,
            InventoryType = inventoryEntity.InventoryType?.Name ?? "Bilinmiyor",
            InventoryTypeId = inventoryEntity.InventoryTypeId
        };
        return response;
    }
}
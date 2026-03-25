using EmployeeTracing.Application.Repositories.InventoryRepo;
using EmployeeTracing.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EmployeeTracing.Application.Features.Queries.Inventory.GetAllInventories;

public class GetAllInventoriesQueryHandler :  IRequestHandler<GetAllInventoriesQueryRequest, List<GetAllInventoriesQueryResponse>>
{
    private readonly IInventoryReadRepo _inventoryReadRepo;

    public GetAllInventoriesQueryHandler(IInventoryReadRepo inventoryReadRepo)
    {
        _inventoryReadRepo = inventoryReadRepo;
    }

    public async Task<List<GetAllInventoriesQueryResponse>> Handle(GetAllInventoriesQueryRequest request, CancellationToken cancellationToken)
    {
        IQueryable<InventoryEntity> inventories =  _inventoryReadRepo.GetAll();
        return await inventories.Select(e => new GetAllInventoriesQueryResponse()
        { 
            Id = e.Id,
            Brand = e.Brand,
            Model = e.Model,
            SerialNumber = e.SerialNumber,
            Photos = e.Photos,
            State = e.State,
            InventoryTypeId = e.InventoryTypeId,
            InventoryTypeName = e.InventoryType.Name
            
        }).ToListAsync(cancellationToken);

    }
}
using EmployeeTracing.Application.Repositories.InventoryRepo;
using EmployeeTracing.Application.Repositories.InventoryTypeRepo;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EmployeeTracing.Application.Features.Queries.Inventory.GetInventoryByType;

public class
    GetInventoryByTypeQueryHandler : IRequestHandler<GetInventoryByTypeQueryRequest,
    List<GetInventoryByTypeQueryResponse>>
{
    private readonly IInventoryTypeReadRepo _inventoryTypeReadRepo;
    private readonly IInventoryReadRepo _inventoryReadRepo;

    public GetInventoryByTypeQueryHandler(IInventoryTypeReadRepo inventoryTypeReadRepo,
        IInventoryReadRepo inventoryReadRepo)
    {
        _inventoryTypeReadRepo = inventoryTypeReadRepo;
        _inventoryReadRepo = inventoryReadRepo;
    }

    public async Task<List<GetInventoryByTypeQueryResponse>> Handle(GetInventoryByTypeQueryRequest request,
        CancellationToken cancellationToken)
    {
        var inventoryTypes = await _inventoryTypeReadRepo.GetAll().ToListAsync();
        List<GetInventoryByTypeQueryResponse> result = new List<GetInventoryByTypeQueryResponse>();
        foreach (var inventoryType in inventoryTypes)
        {
            var filteredInventory = await _inventoryReadRepo.GetWhere
                (inventory => inventory.InventoryTypeId == inventoryType.Id).ToListAsync();
            var response = new GetInventoryByTypeQueryResponse()
            {
                TypeName = inventoryType.Name,
                Count = filteredInventory.Count
            };
            result.Add(response);
        }

        return result;
    }
}
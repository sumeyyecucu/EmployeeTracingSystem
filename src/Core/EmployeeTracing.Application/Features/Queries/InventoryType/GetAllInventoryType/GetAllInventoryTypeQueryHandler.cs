using EmployeeTracing.Application.Repositories.InventoryTypeRepo;
using EmployeeTracing.Domain.Entities.LookupEntities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EmployeeTracing.Application.Features.Queries.InventoryType.GetAllInventoryType;

public class GetAllInventoryTypeQueryHandler : IRequestHandler<GetAllInventoryTypeQueryRequest, List< GetAllInventoryTypeQueryResponse>>
{
    private readonly IInventoryTypeReadRepo _ınventoryTypeReadRepo;

    public GetAllInventoryTypeQueryHandler(IInventoryTypeReadRepo ınventoryTypeReadRepo)
    {
        _ınventoryTypeReadRepo = ınventoryTypeReadRepo;
    }

    public async Task<List<GetAllInventoryTypeQueryResponse>> Handle(GetAllInventoryTypeQueryRequest request, CancellationToken cancellationToken)
    {
        IQueryable<InventoryTypeEntity> inventories = _ınventoryTypeReadRepo.GetAll();
        return await inventories.Select(e => new GetAllInventoryTypeQueryResponse()
        {
            InventoryTypeId = e.Id,
            InventoryTypeName = e.Name,
        }).ToListAsync();

    }
}
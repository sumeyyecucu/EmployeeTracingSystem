using EmployeeTracing.Application.Repositories.DebitRepo;
using EmployeeTracing.Application.Repositories.InventoryRepo;
using EmployeeTracing.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EmployeeTracing.Application.Features.Debit.Queries.GetActiveInventories;

public class
    GetActiveInventoriesQueryHandler : IRequestHandler<GetActiveInventoriesQueryRequest,
    List<GetActiveInventoriesQueryResponse>>
{
    private readonly IDebitReadRepo _debitReadRepo;

    public GetActiveInventoriesQueryHandler(IDebitReadRepo debitReadRepo)
    {
        _debitReadRepo = debitReadRepo;

    }

    public async Task<List<GetActiveInventoriesQueryResponse>> Handle(GetActiveInventoriesQueryRequest request,
        CancellationToken cancellationToken)
    {
        var responses = await _debitReadRepo
            .GetWhere(x => x.DeliveryDate <= DateTime.UtcNow &&
                           (x.RevocationDate == null || x.RevocationDate > DateTime.UtcNow))
            .SelectMany(debit => debit.Inventory.Select(inventory => new GetActiveInventoriesQueryResponse
            {
                Brand = inventory.Brand,
                Model = inventory.Model,
                SerialNumber = inventory.SerialNumber,
                InventoryType = inventory.InventoryType.Name,
                State = inventory.State,
                AssignedEmployeeName = debit.Employee.NameSurname
            }))
            .ToListAsync(cancellationToken);
        return responses;


    }
}
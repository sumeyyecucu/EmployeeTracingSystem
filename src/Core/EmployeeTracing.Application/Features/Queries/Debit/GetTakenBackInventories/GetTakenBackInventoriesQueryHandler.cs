using EmployeeTracing.Application.Repositories.DebitRepo;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EmployeeTracing.Application.Features.Debit.Queries.GetTakenBackInventories;

public class GetTakenBackInventoriesQueryHandler : IRequestHandler<GetTakenBackInventoriesQueryRequest,List<GetTakenBackInventoriesQueryResponse>>
{
    private readonly IDebitReadRepo _debitReadRepo;

    public GetTakenBackInventoriesQueryHandler(IDebitReadRepo debitReadRepo)
    {
        _debitReadRepo = debitReadRepo;
    }

    public async Task<List<GetTakenBackInventoriesQueryResponse>> Handle(GetTakenBackInventoriesQueryRequest request, CancellationToken cancellationToken)
    {
        var responses = await _debitReadRepo
            .GetWhere(x=>x.RevocationDate != null && x.RevocationDate < DateTime.UtcNow)
            .SelectMany(debit => debit.Inventory.Select(inventory => new GetTakenBackInventoriesQueryResponse()
            {
                Brand = inventory.Brand,
                Model = inventory.Model,
                SerialNumber = inventory.SerialNumber,
                InventoryType = inventory.InventoryType.Name,
                State = inventory.State,
                AssignedEmployeeName = debit.Employee.NameSurname,
                ReavocationDate = debit.RevocationDate
            }))
            .ToListAsync(cancellationToken);
        return responses;
    }
}
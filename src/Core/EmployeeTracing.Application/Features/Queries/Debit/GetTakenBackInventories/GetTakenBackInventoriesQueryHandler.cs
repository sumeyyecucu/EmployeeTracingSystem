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
            .Select(debit => new GetTakenBackInventoriesQueryResponse()
            {
                Brand = debit.Inventory.Brand,
                Model = debit.Inventory.Model,
                SerialNumber = debit.Inventory.SerialNumber,
                InventoryType = debit.Inventory.InventoryType.Name,
                RevocationDate = debit.RevocationDate,
                State = debit.Inventory.State,
                AssignedEmployeeName = debit.Employee.NameSurname
            })
            .ToListAsync(cancellationToken);
        return responses;
    }
}
using EmployeeTracing.Application.Repositories.DebitRepo;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EmployeeTracing.Application.Features.Queries.Debit.GetAllDebits;

public class GetAllDebitsQueryHandler : IRequestHandler<GetAllDebitsQueryRequest,List<GetAllDebitsQueryResponse>>
{
    private readonly IDebitReadRepo _debitReadRepo;

    public GetAllDebitsQueryHandler(IDebitReadRepo debitReadRepo)
    {
        _debitReadRepo = debitReadRepo;
    }

    public async Task<List<GetAllDebitsQueryResponse>> Handle(GetAllDebitsQueryRequest request, CancellationToken cancellationToken)
    {
        var response =  _debitReadRepo.GetAll();
        if (request.EmployeeId.HasValue)
            response = response.Where(x => x.EmployeeId == request.EmployeeId.Value);
        else if (request.OnlyActive == true)
            response = response.Where(x =>
                x.DeliveryDate <= DateTime.UtcNow && (x.RevocationDate == null || x.RevocationDate > DateTime.UtcNow));
                                           
        else if (request.OnlyPassive == true)
            response = response.Where(x => x.RevocationDate != null && x.RevocationDate < DateTime.UtcNow);
        
        return await response.Select(debit=>new GetAllDebitsQueryResponse()
            {
                Id = debit.Id,
                DeliveryDate = debit.DeliveryDate,
                RevocationDate = debit.RevocationDate,
                EmployeeId = debit.EmployeeId,
                EmployeeName = debit.Employee.NameSurname,
                InventoryId = debit.InventoryId,
                InventoryBrand = debit.Inventory.Brand,
                InventoryModel = debit.Inventory.Model,
            }).ToListAsync();
        
        
    }
}
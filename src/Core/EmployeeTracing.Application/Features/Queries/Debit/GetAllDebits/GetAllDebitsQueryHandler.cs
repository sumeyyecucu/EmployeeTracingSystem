using EmployeeTracing.Application.Repositories.DebitRepo;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EmployeeTracing.Application.Features.Queries.Debit.GetAllDebits;

public class GetAllDebitsCommandHandler : IRequestHandler<GetAllDebitsCommandRequest,List<GetAllDebitsCommandResponse>>
{
    private readonly IDebitReadRepo _debitReadRepo;

    public GetAllDebitsCommandHandler(IDebitReadRepo debitReadRepo)
    {
        _debitReadRepo = debitReadRepo;
    }

    public async Task<List<GetAllDebitsCommandResponse>> Handle(GetAllDebitsCommandRequest request, CancellationToken cancellationToken)
    {
        var response =  await _debitReadRepo.GetAll()
            .Select(debit => new GetAllDebitsCommandResponse()
            {
                DeliveryDate = debit.DeliveryDate,
                RevocationDate = debit.RevocationDate,
                EmployeeId = debit.EmployeeId,
                EmployeeName = debit.Employee.NameSurname,
                InventoryId = debit.InventoryId,
                InventoryBrand = debit.Inventory.Brand,
                InventoryModel = debit.Inventory.Model,
            }).ToListAsync();
        return response;
        
    }
}
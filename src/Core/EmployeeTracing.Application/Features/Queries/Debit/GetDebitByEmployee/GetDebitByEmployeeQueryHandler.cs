using EmployeeTracing.Application.Repositories.DebitRepo;
using EmployeeTracing.Application.RequestDtos.Inventory;
using EmployeeTracing.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EmployeeTracing.Application.Features.Debit.Queries.GetDebitByEmployee;

public class GetDebitByEmployeeQueryHandler : IRequestHandler<GetDebitByEmployeeQueryRequest,
    IQueryable<GetDebitByEmployeeQueryResponse>>
{
    private readonly IDebitReadRepo _debitReadRepo;

    public GetDebitByEmployeeQueryHandler(IDebitReadRepo debitReadRepo)
    {
        _debitReadRepo = debitReadRepo;
    }

    public async Task<IQueryable<GetDebitByEmployeeQueryResponse>> Handle(GetDebitByEmployeeQueryRequest request,
        CancellationToken cancellationToken)
    {
        List<DebitEntity> debits =
            await _debitReadRepo.GetWhere(x => x.EmployeeId == request.Id).ToListAsync(cancellationToken);
        ICollection<GetDebitByEmployeeQueryResponse> debitResponses = new List<GetDebitByEmployeeQueryResponse>();

        foreach (var debit in debits)
        {
            List<GetInventoryDto> inventoryResponses = new List<GetInventoryDto>();

            inventoryResponses.Add(
                new GetInventoryDto
                {
                    Brand = debit.Inventory.Brand,
                    Model = debit.Inventory.Model,
                    SerialNumber = debit.Inventory.SerialNumber,
                    State = debit.Inventory.State,
                    InventoryType = debit.Inventory.InventoryType.Name
                });
            debitResponses.Add(
                new GetDebitByEmployeeQueryResponse
                {
                    DeliveryDate = debit.DeliveryDate,
                    RevocationDate = debit.RevocationDate,
                    Inventory = inventoryResponses,
                });
        }

        return debitResponses.AsQueryable();

    }
}

       
    

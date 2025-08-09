using EmployeeTracing.Application.Repositories.DebitRepo;
using EmployeeTracing.Application.RequestDtos.Inventory;
using EmployeeTracing.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EmployeeTracing.Application.Features.Debit.Queries.GetDebitByEmployee;
public class GetDebitByEmployeeQueryHandler : IRequestHandler<GetDebitByEmployeeQueryRequest, ICollection<GetDebitByEmployeeQueryResponse>>
{
    private readonly IDebitReadRepo _debitReadRepo;

    public GetDebitByEmployeeQueryHandler(IDebitReadRepo debitReadRepo)
    {
        _debitReadRepo = debitReadRepo;
    }

    public async Task<ICollection<GetDebitByEmployeeQueryResponse>> Handle(GetDebitByEmployeeQueryRequest request,
        CancellationToken cancellationToken)
    {
        List<DebitEntity> debits = await  _debitReadRepo.GetWhere(x => x.EmployeeId == request.EmployeeId).ToListAsync(cancellationToken);
        ICollection<GetDebitByEmployeeQueryResponse> debitResponses = new List<GetDebitByEmployeeQueryResponse>();
        
        foreach (var debit in debits)
        {
            List<GetInventoryDto> inventoryResponses = new List<GetInventoryDto>();
            foreach (var inventory in debit.Inventory)
            {
                inventoryResponses.Add(
                    new GetInventoryDto
                    {
                        Brand = inventory.Brand,
                        Model = inventory.Model,
                        SerialNumber = inventory.SerialNumber,
                        State = inventory.State,
                        InventoryType = inventory.InventoryType.Name
                    });

            }

            debitResponses.Add(
                new GetDebitByEmployeeQueryResponse
                {
                    DeliveryDate = debit.DeliveryDate,
                    RevocationDate = debit.RevocationDate,
                    Inventory = inventoryResponses,
                });
        }

        return debitResponses;
    }
}
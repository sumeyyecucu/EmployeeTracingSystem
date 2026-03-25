using EmployeeTracing.Application.Features.Commands.Inventory.UpdateInventory;
using EmployeeTracing.Application.Features.Queries.Inventory.GetInventoryById;
using EmployeeTracing.Application.Repositories.DebitRepo;
using EmployeeTracing.Application.Repositories.InventoryRepo;
using EmployeeTracing.Domain.Entities;
using MediatR;

namespace EmployeeTracing.Application.Features.Queries.Debit.GetDebitById;

public class GetDebitByIdQueryHandler : IRequestHandler<GetDebitByIdQueryRequest, GetDebitByIdQueryResponse>
{
    private readonly IDebitReadRepo _debitReadRepo;

    public GetDebitByIdQueryHandler(IDebitReadRepo debitReadRepo)
    {
        _debitReadRepo = debitReadRepo;
    }

    public async Task<GetDebitByIdQueryResponse> Handle(GetDebitByIdQueryRequest request, CancellationToken cancellationToken)
    {
        DebitEntity debitEntity = await _debitReadRepo.GetWithIncludeAsync(request.Id);
        
        if (debitEntity == null)
        {
            throw new ArgumentException($"Envanter bulunamadı. ID: {request.Id}");
        }
        
        GetDebitByIdQueryResponse response = new()
        {
            Id = debitEntity.Id,
            DeliveryDate = debitEntity.DeliveryDate,
            RevocationDate = debitEntity.RevocationDate,
            EmployeeId = debitEntity.EmployeeId,
            EmployeeName = debitEntity.Employee.NameSurname,
            InventoryId = debitEntity.InventoryId,
            InventoryBrand = debitEntity.Inventory.Brand,
            InventoryModel = debitEntity.Inventory.Model,
            PhotoDtos =  debitEntity.Photos?.Select(e=> new InventoryPhotoDto
            { 
                Id = e.Id,
                Url = e.Path,
            }).ToList(),
        };
        return response;
    }
    }

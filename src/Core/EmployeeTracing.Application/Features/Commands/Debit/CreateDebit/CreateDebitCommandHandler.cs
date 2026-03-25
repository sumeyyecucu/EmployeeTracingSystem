using EmployeeTracing.Application.Repositories.DebitRepo;
using EmployeeTracing.Application.Repositories.DepartmentRepo;
using EmployeeTracing.Domain.Entities;
using MediatR;

namespace EmployeeTracing.Application.Features.Commands.Debit.CreateDebit;

public class CreateDebitCommandHandler : IRequestHandler<CreateDebitCommandRequest, CreateDebitCommandResponse>
{
    private readonly IDebitWriteRepo _debitWriteRepo;

    public CreateDebitCommandHandler(IDebitWriteRepo debitWriteRepo)
    {
        _debitWriteRepo = debitWriteRepo;
    }

    public async Task<CreateDebitCommandResponse> Handle(CreateDebitCommandRequest request, CancellationToken cancellationToken)
    {
        var entity = DebitEntity.Create(
            Guid.NewGuid(), 
            request.DeliveryDate, 
            request.RevocationDate,
            request.EmployeeId,
            request.InventoryId);
        await _debitWriteRepo.AddAsync(entity);
        await _debitWriteRepo.SaveAsync();
        return new CreateDebitCommandResponse()
        {
            Id = entity.Id
        };
    }
}
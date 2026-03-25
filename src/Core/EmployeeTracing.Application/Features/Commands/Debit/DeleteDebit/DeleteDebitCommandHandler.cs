using EmployeeTracing.Application.Features.Commands.Inventory.DeleteInventory;
using EmployeeTracing.Application.Repositories.DebitRepo;
using MediatR;

namespace EmployeeTracing.Application.Features.Commands.Debit.DeleteDebit;

public class DeleteDebitCommandHandler :  IRequestHandler<DeleteDebitCommandRequest>
{
    private readonly IDebitWriteRepo _debitWriteRepo;

    public DeleteDebitCommandHandler(IDebitWriteRepo debitWriteRepo)
    {
        _debitWriteRepo = debitWriteRepo;
    }

    public async Task Handle(DeleteDebitCommandRequest request, CancellationToken cancellationToken)
    {
        await _debitWriteRepo.RemoveAsync(request.Id);
        await _debitWriteRepo.SaveAsync();
    }
}
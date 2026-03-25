using MediatR;

namespace EmployeeTracing.Application.Features.Commands.Debit.CreateDebit;

public class CreateDebitCommandRequest :  IRequest<CreateDebitCommandResponse>
{
    public Guid Id { get; set; }
    public Guid InventoryId { get; set; }
    public DateTime? DeliveryDate { get;  set; }
    public DateTime? RevocationDate { get; set; }
    public Guid EmployeeId { get; set; }
}
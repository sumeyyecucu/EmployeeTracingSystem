using MediatR;

namespace EmployeeTracing.Application.Features.Commands.Debit.DeleteDebit;

public class DeleteDebitCommandRequest : IRequest
{
    public Guid Id { get; set; }
}
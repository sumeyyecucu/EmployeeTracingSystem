using MediatR;

namespace EmployeeTracing.Application.Features.Queries.Debit.GetDebitById;

public class GetDebitByIdQueryRequest : IRequest<GetDebitByIdQueryResponse>
{
    public Guid Id { get; set; }
}
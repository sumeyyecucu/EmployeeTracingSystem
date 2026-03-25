using MediatR;

namespace EmployeeTracing.Application.Features.Debit.Queries.GetDebitByEmployee;

public class GetDebitByEmployeeQueryRequest : IRequest<IQueryable<GetDebitByEmployeeQueryResponse>>
{
  public Guid Id { get; set; }  
}
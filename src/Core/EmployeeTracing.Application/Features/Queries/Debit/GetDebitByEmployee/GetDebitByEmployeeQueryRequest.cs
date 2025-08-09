using MediatR;

namespace EmployeeTracing.Application.Features.Debit.Queries.GetDebitByEmployee;

public class GetDebitByEmployeeQueryRequest : IRequest<ICollection<GetDebitByEmployeeQueryResponse>>
{
  public Guid EmployeeId { get; set; }  
}
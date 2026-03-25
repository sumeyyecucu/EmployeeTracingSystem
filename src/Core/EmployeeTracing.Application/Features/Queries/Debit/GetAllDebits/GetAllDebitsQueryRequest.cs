using MediatR;

namespace EmployeeTracing.Application.Features.Queries.Debit.GetAllDebits;

public class GetAllDebitsQueryRequest : IRequest<List<GetAllDebitsQueryResponse>>
{
    public Guid? EmployeeId { get; set; }
    public bool? OnlyActive { get; set; }
    public bool? OnlyPassive { get; set; }
    
}
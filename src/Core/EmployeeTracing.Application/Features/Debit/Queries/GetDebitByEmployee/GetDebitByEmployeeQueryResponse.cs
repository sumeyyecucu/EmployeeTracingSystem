using EmployeeTracing.Application.RequestDtos.Inventory;
using EmployeeTracing.Domain.Entities;

namespace EmployeeTracing.Application.Features.Debit.Queries.GetDebitByEmployee;

public class GetDebitByEmployeeQueryResponse
{
    public DateTime? DeliveryDate { get;  set; }
    public DateTime? RevocationDate { get; set; }
    public ICollection<GetInventoryDto> Inventory { get; set; }
}
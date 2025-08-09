using EmployeeTracing.Domain.Entities;

namespace EmployeeTracing.Application.Features.Debit.Queries.GetTakenBackInventories;

public class GetTakenBackInventoriesQueryResponse 
{
    public string? Brand { get; set; }
    public string? Model { get; set; }
    public int SerialNumber { get; set; }
    public string? InventoryType { get; set; }
    public State State { get; set; }
    public DateTime? ReavocationDate { get; set; }
    public string? AssignedEmployeeName { get; set; }
}
using EmployeeTracing.Domain.Entities;

namespace EmployeeTracing.Application.Features.Queries.Debit.GetActiveInventories;

public class GetActiveInventoriesQueryResponse
{
    public string? Brand { get; set; }
    public string? Model { get; set; }
    public string? SerialNumber { get; set; }
    public string? InventoryType { get; set; }
    public State State { get; set; }
    public string? AssignedEmployeeName { get; set; }
    
}
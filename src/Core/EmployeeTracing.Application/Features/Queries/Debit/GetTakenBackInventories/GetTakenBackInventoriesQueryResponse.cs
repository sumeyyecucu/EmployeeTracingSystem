using EmployeeTracing.Domain.Entities;

namespace EmployeeTracing.Application.Features.Debit.Queries.GetTakenBackInventories;

public class GetTakenBackInventoriesQueryResponse 
{
    public string? Brand { get; set; }
    public string? Model { get; set; }
    public string? SerialNumber { get; set; }
    public string? InventoryType { get; set; }
    public State State { get; set; }
    public DateTime? RevocationDate { get; set; }
    public string? AssignedEmployeeName { get; set; }
}
using EmployeeTracing.Domain.Entities;

namespace EmployeeTracing.Application.Dtos.Inventory;

public class GetInventoryDto
{
    public string? Brand { get; set; }
    public string? Model { get; set; }
    public string? SerialNumber { get; set; }
    public string? InventoryType { get; set; }
    public State State { get; set; }
}

using EmployeeTracing.Application.RequestDtos.Photo;
using EmployeeTracing.Domain.Entities;
using EmployeeTracing.Domain.Entities.LookupEntities;

namespace EmployeeTracing.Application.RequestDtos.Inventory;

public class GetInventoryDto
{
    public string? Brand { get; set; }
    public string? Model { get; set; }
    public int SerialNumber { get; set; }
    public string? InventoryType { get; set; }
    public State State { get; set; }
}
using EmployeeTracing.Domain.Entities;
using EmployeeTracing.Domain.Entities.LookupEntities;

namespace EmployeeTracing.Application.Features.Queries.Inventory.GetAllInventories;

public class GetAllInventoriesQueryResponse
{
    public Guid Id { get; set; }
    public string? Brand { get; set; }
    public string? Model { get; set; }
    public string? SerialNumber { get; set; }
    public ICollection<PhotoEntity>? Photos { get;  set; }
    public State State { get; set; }
    public Guid InventoryTypeId { get; set; }
    public string? InventoryTypeName { get; set; }
}
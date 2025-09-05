using EmployeeTracing.Domain.Entities;
using EmployeeTracing.Domain.Entities.LookupEntities;

namespace EmployeeTracing.Application.Features.Queries.Inventory;

public class GetAllInventoriesQueryResponse
{
    public string? Brand { get; set; }
    public string? Model { get; set; }
    public int SerialNumber { get; set; }
    public ICollection<PhotoEntity>? Photos { get;  set; }
    public State State { get; set; }
    public Guid InventoryTypeId { get; set; }
    public string? InventoryTypeName { get; set; }
}
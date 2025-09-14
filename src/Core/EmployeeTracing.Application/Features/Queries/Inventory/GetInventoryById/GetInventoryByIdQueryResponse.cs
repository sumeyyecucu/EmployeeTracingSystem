using EmployeeTracing.Application.Features.Commands.Inventory.UpdateInventory;
using EmployeeTracing.Domain.Entities;

namespace EmployeeTracing.Application.Features.Queries.Inventory.GetInventoryById;

public class GetInventoryByIdQueryResponse
{
    public Guid Id { get; set; }
    public string? Brand { get; set; }
    public string? Model { get; set; }
    public string? SerialNumber { get; set; }
    public List<InventoryPhotoDto> PhotoDtos { get; set; }
    public State State { get; set; }
    public Guid InventoryTypeId { get; set; }
    public string InventoryType { get; set; }
}
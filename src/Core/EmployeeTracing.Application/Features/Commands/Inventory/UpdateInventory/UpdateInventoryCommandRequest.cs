using EmployeeTracing.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EmployeeTracing.Application.Features.Commands.Inventory.UpdateInventory;

public class UpdateInventoryCommandRequest : IRequest<UpdateInventoryCommandResponse>
{
    public Guid Id { get; set; }
    public string? Brand { get; set; }
    public string? Model { get; set; }
    public string? SerialNumber { get; set; }
    public State State { get; set; }
    public Guid InventoryTypeId { get; set; } 
    public List<InventoryPhotoDto> ExistingPhotos { get; set; } = new(); 
    // Kullanıcı "kaldır" dediği var olan fotoların id’leri
    public List<Guid> DeletedPhotoIds { get; set; } = new();
}

public class InventoryPhotoDto
{
    public Guid Id { get; set; }
    public string Url { get; set; } = default!;
}
     

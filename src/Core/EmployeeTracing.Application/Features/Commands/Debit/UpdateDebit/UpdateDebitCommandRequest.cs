using EmployeeTracing.Application.Features.Commands.Inventory.UpdateInventory;
using MediatR;

namespace EmployeeTracing.Application.Features.Commands.Debit.UpdateDebit;

public class UpdateDebitCommandRequest :  IRequest<UpdateDebitCommandResponse>
{
    public Guid Id { get; set; }
    public Guid InventoryId { get; set; }
    public DateTime? DeliveryDate { get;  set; }
    public DateTime? RevocationDate { get; set; }
    public Guid EmployeeId { get; set; }
    public List<InventoryPhotoDto> ExistingPhotos { get; set; } = new(); 
    // Kullanıcı "kaldır" dediği var olan fotoların id’leri
    public List<Guid> DeletedPhotoIds { get; set; } = new();
}


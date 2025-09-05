using System.ComponentModel.DataAnnotations.Schema;
using EmployeeTracing.Domain.Entities.BaseEntities;
using EmployeeTracing.Domain.Entities.LookupEntities;

namespace EmployeeTracing.Domain.Entities;

public class DebitEntity : BaseEntity
{
    [Column(TypeName = "date")]
    public DateTime? DeliveryDate { get;  private set; }
    [Column(TypeName = "date")]
    public DateTime? RevocationDate { get; private set; }
    public ICollection<PhotoEntity>? Photos { get; set; }
    public Guid EmployeeId { get; private set; }
    public EmployeeEntity Employee { get; set; }
    public Guid InventoryId { get; private set; }
    public InventoryEntity Inventory { get; set; }

    private DebitEntity(Guid id,DateTime? deliveryDate, DateTime? revocationDate, Guid employeeId,Guid inventoryId)
    {
        Id = id;
        DeliveryDate = deliveryDate;
        RevocationDate = revocationDate;
        EmployeeId = employeeId;
        InventoryId = inventoryId;
    }

    public static DebitEntity Create(Guid id,DateTime? deliveryDate, DateTime? revocationDate, Guid employeeId, Guid inventoryId)
    {
        if (!deliveryDate.HasValue || !revocationDate.HasValue)
        {
            throw new ArgumentException("One of delivery and revocation dates must be specified");
        }

        if (revocationDate.Value < deliveryDate.Value)
        {
            throw new ArgumentException("Revocation date must be earlier than delivery date");
        }
        return new DebitEntity(id,deliveryDate, revocationDate, employeeId, inventoryId);
    }

    public void Update(DateTime? deliveryDate, DateTime? revocationDate, Guid employeeId,
        Guid inventoryId)
    {
        DeliveryDate = deliveryDate;
        RevocationDate = revocationDate;
        EmployeeId = employeeId;
        InventoryId = inventoryId;
    }

}
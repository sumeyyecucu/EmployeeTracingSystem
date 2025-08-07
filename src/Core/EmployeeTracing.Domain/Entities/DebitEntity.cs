using EmployeeTracing.Domain.Entities.BaseEntities;
using EmployeeTracing.Domain.Entities.LookupEntities;

namespace EmployeeTracing.Domain.Entities;

public class DebitEntity : BaseEntity
{
    public DateTime? DeliveryDate { get;  private set; }
    public DateTime? RevocationDate { get; private set; }
    public Guid? EmployeeId { get; private set; }
    public EmployeeEntity Employee { get; private set; }
    public ICollection<InventoryEntity> Inventory { get; private set; }

    private DebitEntity(Guid id,DateTime? deliveryDate, DateTime? revocationDate)
    {
        Id = id;
        DeliveryDate = deliveryDate;
        RevocationDate = revocationDate;
    }

    public static DebitEntity Create(Guid id,DateTime? deliveryDate, DateTime? revocationDate)
    {
        if (!deliveryDate.HasValue || !revocationDate.HasValue)
        {
            throw new ArgumentException("One of delivery and revocation dates must be specified");
        }

        if (revocationDate.Value < deliveryDate.Value)
        {
            throw new ArgumentException("Revocation date must be earlier than delivery date");
        }
        return new DebitEntity(id,deliveryDate, revocationDate);
    } 

}
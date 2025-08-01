using EmployeeTracing.Domain.Entities.BaseEntities;
using EmployeeTracing.Domain.Entities.LookupEntities;

namespace EmployeeTracing.Domain.Entities;

public class DebitEntity : IEntity
{
    public Guid Id { get; set; }
    public DateTime? DeliveryDate { get;  private set; }
    public DateTime? RevocationDate { get; private set; }
    public Guid? AssignedEmployeeId { get; private set; }
    public ICollection<PhotoEntity>? Photos { get; private set; }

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
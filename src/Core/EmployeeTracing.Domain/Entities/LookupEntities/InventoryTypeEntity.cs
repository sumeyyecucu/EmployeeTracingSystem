using EmployeeTracing.Domain.Entities.BaseEntities;

namespace EmployeeTracing.Domain.Entities.LookupEntities;

public class InventoryTypeEntity : BaseEntity
{ 
    public string Name { get;private set; }
    public ICollection<InventoryEntity> Inventories { get; set; }

    private InventoryTypeEntity(string name)
    {
        Name = name;
    }

    public static InventoryTypeEntity Create(string name)
    {
        return new InventoryTypeEntity(name);
    }
}
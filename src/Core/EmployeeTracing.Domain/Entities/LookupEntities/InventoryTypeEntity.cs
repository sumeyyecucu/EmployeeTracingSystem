using EmployeeTracing.Domain.Entities.BaseEntities;

namespace EmployeeTracing.Domain.Entities.LookupEntities;

public class InventoryTypeEntity : IEntity
{
    public Guid Id { get; set; }
    public string Name { get;private set; }
    public Guid? InventoryId { get;private set; }

    private InventoryTypeEntity(string name)
    {
        Name = name;
    }

    public static InventoryTypeEntity Create(string name)
    {
        return new InventoryTypeEntity(name);
    }
}
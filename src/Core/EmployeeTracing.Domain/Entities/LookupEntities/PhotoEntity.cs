using EmployeeTracing.Domain.Entities.BaseEntities;

namespace EmployeeTracing.Domain.Entities.LookupEntities;

public class PhotoEntity : BaseEntity
{ 
    public string? Name { get;private set; }
    public string Path { get;private set; }
    public Guid? InventoryId { get;private set; }
    public InventoryEntity? Inventory { get;private set; }

    private PhotoEntity(Guid id,string? name, string path, Guid? inventoryId)
    {
        Id = id;
        Name = name;
        Path = path;
        InventoryId = inventoryId;
    }

    public static PhotoEntity Create(Guid id,string? name, string path, Guid? inventoryId)
    {
        return new PhotoEntity(id,name, path, inventoryId);
    }
}

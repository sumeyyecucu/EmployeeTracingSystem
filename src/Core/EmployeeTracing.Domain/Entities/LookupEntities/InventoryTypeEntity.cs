using EmployeeTracing.Domain.Entities.BaseEntities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeTracing.Domain.Entities.LookupEntities;

[Index(nameof(NormalizedName), IsUnique = true)]
public class InventoryTypeEntity : BaseEntity
{ 
    public string Name { get;private set; }
    public string NormalizedName { get; private set; }
    public ICollection<InventoryEntity> Inventories { get; set; }

    private InventoryTypeEntity()
    {
        
    }
    public static InventoryTypeEntity Create(Guid id,string name)
    {

        return new InventoryTypeEntity
        {
            Id = id,
            Name = name,
            NormalizedName = name.ToLower().Trim()
        };
    }
}
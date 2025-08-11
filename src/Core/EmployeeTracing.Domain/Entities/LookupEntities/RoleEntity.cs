using EmployeeTracing.Domain.Entities.BaseEntities;

namespace EmployeeTracing.Domain.Entities.LookupEntities;

public class RoleEntity : BaseEntity
{
    public string Name { get; set; }
    public ICollection<AppUser>? Users { get; set; }
    public ICollection<PermissionGroupEntity>? PermissionGroups { get; set; } = new List<PermissionGroupEntity>();

    
}
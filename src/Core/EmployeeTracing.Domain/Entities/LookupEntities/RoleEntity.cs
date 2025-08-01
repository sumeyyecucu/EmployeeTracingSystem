using EmployeeTracing.Domain.Entities.BaseEntities;

namespace EmployeeTracing.Domain.Entities.LookupEntities;

public class RoleEntity : IEntity
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public ICollection<UserEntity>? Users { get; set; }
    public ICollection<PermissionGroupEntity>? PermissionGroups { get; set; } = new List<PermissionGroupEntity>();

    
}
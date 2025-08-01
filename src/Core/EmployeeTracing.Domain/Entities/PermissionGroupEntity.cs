using EmployeeTracing.Domain.Entities.BaseEntities;
using EmployeeTracing.Domain.Entities.LookupEntities;

namespace EmployeeTracing.Domain.Entities;

public class PermissionGroupEntity : IEntity
{
    public Guid Id { get; set; }
    public string? GroupName { get;private set; } 
    public ICollection<RoleEntity> Roles { get; set; } = new List<RoleEntity>();

    private PermissionGroupEntity(string? groupName)
    {
        GroupName = groupName;
    }

    public static PermissionGroupEntity Create(string? groupName)
    {
        return new PermissionGroupEntity(groupName);
    }
}
using EmployeeTracing.Domain.Entities.BaseEntities;

namespace EmployeeTracing.Domain.Entities.LookupEntities;

public class DepartmentEntity : IEntity
{
    public Guid Id { get; set; }
    public string DepartmentName { get; private set; }
    public List<UserEntity>? Users { get; private set; }
    public List<EmployeeEntity>? Employees { get; private set; }

    private DepartmentEntity(string departmentName)
    {
        DepartmentName = departmentName;   
    }

    public static DepartmentEntity Create(string departmentName)
    {
        return new DepartmentEntity(departmentName);
    }
}
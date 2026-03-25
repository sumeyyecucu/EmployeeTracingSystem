using EmployeeTracing.Domain.Entities.BaseEntities;

namespace EmployeeTracing.Domain.Entities.LookupEntities;

public class DepartmentEntity : BaseEntity
{ 
    public string DepartmentName { get; private set; }
    public string NormalizedName { get; private set; }
    public List<AppUser>? Users { get; private set; }
    public List<EmployeeEntity>? Employees { get; private set; }

    private DepartmentEntity()
    {
        
    } 
    public static DepartmentEntity Create(Guid id,string departmentName)
    {
        return new DepartmentEntity
        {
            Id = id,
            DepartmentName = departmentName,
            NormalizedName = departmentName.ToLower().Trim()
        };
    }
}
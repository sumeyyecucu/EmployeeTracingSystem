using EmployeeTracing.Domain.Entities.BaseEntities;

namespace EmployeeTracing.Domain.Entities;

public class MenuEntity : BaseEntity
{
    public string Name { get; set; }
    public ICollection<EndpointEntity> Endpoints { get; set; }
}
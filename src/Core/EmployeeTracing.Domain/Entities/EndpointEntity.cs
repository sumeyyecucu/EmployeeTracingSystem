using EmployeeTracing.Domain.Entities.BaseEntities;

namespace EmployeeTracing.Domain.Entities;

public class EndpointEntity : BaseEntity
{
    public EndpointEntity()
    {
        Roles = new HashSet<AppRole>();
    }
    public string ActionType { get; set; }
    public string HttpType { get; set; }
    public string Definition { get; set; }
    public string Code { get; set; }
    public string Permission { get; set; } 
    public Guid MenuId { get; set; }
    public MenuEntity Menu { get; set; }
    public ICollection<AppRole> Roles { get; set; }
    
}
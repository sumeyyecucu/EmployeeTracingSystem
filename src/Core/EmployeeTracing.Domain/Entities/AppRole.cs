using Microsoft.AspNetCore.Identity;

namespace EmployeeTracing.Domain.Entities;

public class AppRole : IdentityRole
{
    public ICollection<EndpointEntity> Endpoints { get; set; }
}
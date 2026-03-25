using EmployeeTracing.Application.Repositories.EndpointRepo;
using EmployeeTracing.Domain.Entities;
using EmployeeTracing.Persistence.Context;

namespace EmployeeTracing.Persistence.Repositories.EndpointRepo;

public class EndpointReadRepo : ReadRepo<EndpointEntity>, IEndpointReadRepo
{
    public EndpointReadRepo(EmployeeTracingDbContext context) : base(context)
    {
    }
}
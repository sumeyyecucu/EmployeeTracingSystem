using EmployeeTracing.Application.Repositories.EndpointRepo;
using EmployeeTracing.Domain.Entities;
using EmployeeTracing.Persistence.Context;

namespace EmployeeTracing.Persistence.Repositories.EndpointRepo;

public class EndpointWriteRepo : WriteRepo<EndpointEntity>, IEndpointWriteRepo
{
    public EndpointWriteRepo(EmployeeTracingDbContext context) : base(context)
    {
    }
}
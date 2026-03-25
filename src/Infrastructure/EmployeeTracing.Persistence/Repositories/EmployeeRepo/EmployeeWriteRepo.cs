using EmployeeTracing.Application.Repositories.EmployeeRepo;
using EmployeeTracing.Domain.Entities;
using EmployeeTracing.Persistence.Context;

namespace EmployeeTracing.Persistence.Repositories.EmployeeRepo;

public class EmployeeWriteRepo : WriteRepo<EmployeeEntity> , IEmployeeWriteRepo
{
    public EmployeeWriteRepo(EmployeeTracingDbContext context) : base(context)
    {
    }
}
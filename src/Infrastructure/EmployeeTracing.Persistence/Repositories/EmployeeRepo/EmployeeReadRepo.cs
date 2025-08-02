using EmployeeTracing.Application.Repositories.EmployeeRepo;
using EmployeeTracing.Domain.Entities;
using EmployeeTracing.Persistence.Context;

namespace EmployeeTracing.Persistence.Repositories.EmployeeRepo;

public class EmployeeReadRepo : ReadRepo<EmployeeEntity> , IEmployeeReadRepo
{
    public EmployeeReadRepo(EmployeeTracingDbContext context) : base(context)
    {
    }
}
using EmployeeTracing.Application.Repositories.DepartmentRepo;
using EmployeeTracing.Domain.Entities.LookupEntities;
using EmployeeTracing.Persistence.Context;

namespace EmployeeTracing.Persistence.Repositories.DepartmentRepo;

public class DepartmentReadRepo :   ReadRepo<DepartmentEntity>,IDepartmentReadRepo
{
    public DepartmentReadRepo(EmployeeTracingDbContext context) : base(context)
    {
    }
}
using EmployeeTracing.Application.Repositories.DepartmentRepo;
using EmployeeTracing.Domain.Entities.LookupEntities;
using EmployeeTracing.Persistence.Context;

namespace EmployeeTracing.Persistence.Repositories.DepartmentRepo;

public class DepartmentWriteRepo :  WriteRepo<DepartmentEntity>,IDepartmentWriteRepo 
{
    public DepartmentWriteRepo(EmployeeTracingDbContext context) : base(context)
    {
    }
}
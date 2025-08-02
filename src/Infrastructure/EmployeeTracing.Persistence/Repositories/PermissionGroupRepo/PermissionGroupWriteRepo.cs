using EmployeeTracing.Application.Repositories.PermissionGroupRepo;
using EmployeeTracing.Domain.Entities;
using EmployeeTracing.Persistence.Context;

namespace EmployeeTracing.Persistence.Repositories.PermissionGroupRepo;

public class PermissionGroupWriteRepo : WriteRepo<PermissionGroupEntity> , IPermissionGroupWriteRepo
{
    public PermissionGroupWriteRepo(EmployeeTracingDbContext context) : base(context)
    {
    }
}
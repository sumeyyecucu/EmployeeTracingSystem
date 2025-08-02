using EmployeeTracing.Application.Repositories.PermissionGroupRepo;
using EmployeeTracing.Domain.Entities;
using EmployeeTracing.Persistence.Context;

namespace EmployeeTracing.Persistence.Repositories.PermissionGroupRepo;

public class PermissionGroupReadRepo : ReadRepo<PermissionGroupEntity> , IPermissionGroupReadRepo
{
    public PermissionGroupReadRepo(EmployeeTracingDbContext context) : base(context)
    {
    }
}
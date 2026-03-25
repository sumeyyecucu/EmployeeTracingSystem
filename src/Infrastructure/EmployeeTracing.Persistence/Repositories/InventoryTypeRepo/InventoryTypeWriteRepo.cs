using EmployeeTracing.Application.Repositories.InventoryTypeRepo;
using EmployeeTracing.Domain.Entities.LookupEntities;
using EmployeeTracing.Persistence.Context;

namespace EmployeeTracing.Persistence.Repositories.InventoryTypeRepo;

public class InventoryTypeWriteRepo  :WriteRepo<InventoryTypeEntity>, IInventoryTypeWriteRepo
{
    public InventoryTypeWriteRepo(EmployeeTracingDbContext context) : base(context)
    {
    }
}
using EmployeeTracing.Application.Repositories.InventoryTypeRepo;
using EmployeeTracing.Domain.Entities.LookupEntities;
using EmployeeTracing.Persistence.Context;

namespace EmployeeTracing.Persistence.Repositories.InventoryTypeRepo;

public class InventoryTypeReadRepo :  ReadRepo<InventoryTypeEntity>,IInventoryTypeReadRepo
{
    public InventoryTypeReadRepo(EmployeeTracingDbContext context) : base(context)
    {
    }
}
using EmployeeTracing.Application.Repositories.InventoryRepo;
using EmployeeTracing.Domain.Entities;
using EmployeeTracing.Persistence.Context;

namespace EmployeeTracing.Persistence.Repositories.InventoryRepo;

public class InventoryWriteRepo : WriteRepo<InventoryEntity> , IInventoryWriteRepo
{
    public InventoryWriteRepo(EmployeeTracingDbContext context) : base(context)
    {
    }
}
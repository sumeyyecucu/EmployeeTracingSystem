using EmployeeTracing.Application.Repositories.InventoryRepo;
using EmployeeTracing.Domain.Entities;
using EmployeeTracing.Persistence.Context;

namespace EmployeeTracing.Persistence.Repositories.InventoryRepo;

public class InventoryReadRepo : ReadRepo<InventoryEntity> , IInventoryReadRepo
{
    public InventoryReadRepo(EmployeeTracingDbContext context) : base(context)
    {
    }
}
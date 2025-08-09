using EmployeeTracing.Application.Repositories.InventoryRepo;
using EmployeeTracing.Domain.Entities;
using EmployeeTracing.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace EmployeeTracing.Persistence.Repositories.InventoryRepo;

public class InventoryReadRepo : ReadRepo<InventoryEntity> , IInventoryReadRepo
{
    private readonly EmployeeTracingDbContext _context;
    
    public InventoryReadRepo( EmployeeTracingDbContext context) : base(context)
    {
        _context = context;
    }
  

    public async Task<InventoryEntity?> GetWithIncludesAsync(Guid id)
    {
        return await _context.Set<InventoryEntity>()
            .Include(x => x.InventoryType)
            .Include(x => x.Photos)
            .FirstOrDefaultAsync(x => x.Id == id);
    }

  
}
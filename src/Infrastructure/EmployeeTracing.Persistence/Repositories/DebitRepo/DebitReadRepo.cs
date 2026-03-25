using System.Linq.Expressions;
using EmployeeTracing.Application.Repositories.DebitRepo;
using EmployeeTracing.Domain.Entities;
using EmployeeTracing.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace EmployeeTracing.Persistence.Repositories.DebitRepo;

public class DebitReadRepo : ReadRepo<DebitEntity> , IDebitReadRepo
{
    private readonly EmployeeTracingDbContext _context;
    public DebitReadRepo(EmployeeTracingDbContext context) : base(context)
    {
        _context = context;
    }

    public async Task<DebitEntity?> GetWithIncludeAsync(Guid id)
    {
        return await _context.Set<DebitEntity>()
            .Include(x => x.Inventory)
            .ThenInclude(x => x.InventoryType)
            .Include(x => x.Photos)
            .Include(x => x.Employee)
            .FirstOrDefaultAsync(x=>x.Id==id);


    }
}
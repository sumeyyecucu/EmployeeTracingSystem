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

    public IQueryable<DebitEntity> GetWhere(Expression<Func<DebitEntity, bool>> method)
    {
        return _context.Set<DebitEntity>()
            .Where(method)
            .Include(x => x.Inventory)
            .ThenInclude(x => x.InventoryType)
            .Include(x => x.Employee);


    }
}
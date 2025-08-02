using System.Linq.Expressions;
using EmployeeTracing.Application.Repositories;
using EmployeeTracing.Domain.Entities.BaseEntities;
using EmployeeTracing.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace EmployeeTracing.Persistence.Repositories;

public class ReadRepo <T>:IReadRepo<T> where T : class, IEntity
{
    private readonly EmployeeTracingDbContext _context;

    public ReadRepo(EmployeeTracingDbContext context)
    {
        _context = context;
    }
    public DbSet<T> Table => _context.Set<T>();
    public IQueryable<T> GetAll()=> Table;

    public IQueryable<T> GetWhere(Expression<Func<T, bool>> method)=>Table.Where(method);

    public async Task<T> GetSingleAsync(Expression<Func<T, bool>> method)=>await Table.FirstOrDefaultAsync(method);

    public async Task<T> GetByIdAsync(string id) => await Table.FirstOrDefaultAsync(p => p.Id == Guid.Parse(id));
}
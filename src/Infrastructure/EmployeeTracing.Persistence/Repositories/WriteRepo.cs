using EmployeeTracing.Application.Repositories;
using EmployeeTracing.Domain.Entities.BaseEntities;
using EmployeeTracing.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace EmployeeTracing.Persistence.Repositories;

public class WriteRepo <T>: IWriteRepo<T> where T : BaseEntity
{
    private readonly EmployeeTracingDbContext _context;

    public WriteRepo(EmployeeTracingDbContext context)
    {
        _context = context;
    }
    public DbSet<T> Table => _context.Set<T>();
    public async Task<bool> AddAsync(T entity)
    {
        EntityEntry<T> entityEntry =  await Table.AddAsync(entity);
        return entityEntry.State == EntityState.Added;
    }

    public async Task<bool> AddRangeAsync(List<T> entities)
    {
        await Table.AddRangeAsync(entities);
        return true;
    }

    public bool Update(T entity)
    {
        EntityEntry<T> entityEntry = Table.Update(entity);
        return entityEntry.State == EntityState.Modified;
    }

    public bool RemoveEntity(T entity)
    {
        EntityEntry<T> entityEntry = Table.Remove(entity);
        return entityEntry.State == EntityState.Deleted;
    }
    

    public async  Task<bool> RemoveAsync(Guid id)
    {
        T entity = await Table.FirstOrDefaultAsync(p => p.Id == id);
        if (entity is null)
            return false;
        return RemoveEntity(entity);
    }

    public bool RemoveRange(List<T> entities)
    {
        Table.RemoveRange(entities);
        return true;
    }

    public async Task<int> SaveAsync() => await _context.SaveChangesAsync();
}
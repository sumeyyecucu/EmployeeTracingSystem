using EmployeeTracing.Domain.Entities.BaseEntities;

namespace EmployeeTracing.Application.Repositories;

public interface IWriteRepo <T> : IRepo<T> where T : BaseEntity
{
    Task<bool> AddAsync(T entity);
    Task<bool> AddRangeAsync(List<T> entities);
    bool Update(T entity);
    bool RemoveEntity(T entity);
    Task<bool> RemoveAsync(Guid id);
    bool RemoveRange(List<T> entities);
    Task<int> SaveAsync();
    
    
}
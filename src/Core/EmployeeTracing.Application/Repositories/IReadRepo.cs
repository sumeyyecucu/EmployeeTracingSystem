using System.Linq.Expressions;
using EmployeeTracing.Domain.Entities.BaseEntities;

namespace EmployeeTracing.Application.Repositories;

public interface IReadRepo<T> : IRepo<T>  where T : class, IEntity
{
    IQueryable<T> GetAll();
    IQueryable<T> GetWhere(Expression<Func<T, bool>> method);
    Task<T> GetSingleAsync(Expression<Func<T, bool>> method);
    Task <T> GetByIdAsync(string id);
}
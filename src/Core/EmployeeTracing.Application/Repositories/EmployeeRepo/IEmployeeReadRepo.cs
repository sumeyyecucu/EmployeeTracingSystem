using EmployeeTracing.Domain.Entities;

namespace EmployeeTracing.Application.Repositories.EmployeeRepo;

public interface IEmployeeReadRepo : IReadRepo<EmployeeEntity>
{
    public Task<EmployeeEntity?> GetWithIncludesAsync(Guid id);

}
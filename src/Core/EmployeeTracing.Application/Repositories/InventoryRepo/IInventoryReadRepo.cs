using EmployeeTracing.Domain.Entities;

namespace EmployeeTracing.Application.Repositories.InventoryRepo;

public interface IInventoryReadRepo : IReadRepo<InventoryEntity>
{
    Task<InventoryEntity?> GetWithIncludesAsync(Guid id);
}
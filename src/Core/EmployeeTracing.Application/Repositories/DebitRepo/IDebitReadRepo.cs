using System.Linq.Expressions;
using EmployeeTracing.Domain.Entities;

namespace EmployeeTracing.Application.Repositories.DebitRepo;

public interface IDebitReadRepo : IReadRepo<DebitEntity> 
{
    public Task<DebitEntity?>? GetWithIncludeAsync(Guid id);
}
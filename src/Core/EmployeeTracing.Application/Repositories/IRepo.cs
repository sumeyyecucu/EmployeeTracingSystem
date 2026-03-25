using EmployeeTracing.Domain.Entities.BaseEntities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeTracing.Application.Repositories;

public interface IRepo<T> where T : BaseEntity
{
    DbSet<T> Table  { get;}
}
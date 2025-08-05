using Microsoft.EntityFrameworkCore;

namespace EmployeeTracing.Domain.Entities.BaseEntities;

public class BaseEntity
{
  
  public Guid Id { get; set; }
}
using System.Reflection.Metadata;
using EmployeeTracing.Domain.Entities;
using EmployeeTracing.Domain.Entities.LookupEntities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeTracing.Persistence.Context;

public class EmployeeTracingDbContext : DbContext
{
    public EmployeeTracingDbContext(DbContextOptions<EmployeeTracingDbContext> options) : base(options)
    { }
    public DbSet<UserEntity> Users { get; set; }
    public DbSet<EmployeeEntity> Employees { get; set; }
    public DbSet<InventoryEntity> Inventories { get; set; }
    public DbSet<DebitEntity> Debits { get; set; }
    public DbSet<LeaveEntity> Leaves { get; set; }
    public DbSet<PermissionGroupEntity> PermissionGroups { get; set; } 
    public DbSet<DepartmentEntity> Departments { get; set; }
    public DbSet<DocumentEntity> Documents { get; set; }
    public DbSet<InventoryTypeEntity> InventoryTypes { get; set; }
    public DbSet<PhotoEntity> Photos { get; set; }
    public DbSet<RoleEntity> Roles { get; set; }
    
    
}
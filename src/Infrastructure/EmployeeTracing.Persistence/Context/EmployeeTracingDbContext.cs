using System.Reflection.Metadata;
using EmployeeTracing.Domain.Entities;
using EmployeeTracing.Domain.Entities.LookupEntities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EmployeeTracing.Persistence.Context;

public class EmployeeTracingDbContext : IdentityDbContext<AppUser, AppRole, string>
{
    public EmployeeTracingDbContext(DbContextOptions<EmployeeTracingDbContext> options) : base(options)
    {
    }

    public DbSet<EmployeeEntity> Employees { get; set; }
    public DbSet<InventoryEntity> Inventories { get; set; }
    public DbSet<DebitEntity> Debits { get; set; }
    public DbSet<LeaveEntity> Leaves { get; set; }
    public DbSet<DepartmentEntity> Departments { get; set; }
    public DbSet<DocumentEntity> Documents { get; set; }
    public DbSet<InventoryTypeEntity> InventoryTypes { get; set; }
    public DbSet<PhotoEntity> Photos { get; set; }
    public DbSet<MenuEntity> Menus { get; set; }
    public DbSet<EndpointEntity> Endpoints { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<PhotoEntity>()
            .HasOne(p => p.Debit)
            .WithMany(d => d.Photos)
            .HasForeignKey(p => p.DebitId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<PhotoEntity>()
            .HasOne(p => p.Inventory)
            .WithMany(d => d.Photos)
            .HasForeignKey(p => p.InventoryId)
            .OnDelete(DeleteBehavior.Cascade);
        
        modelBuilder.Entity<DocumentEntity>()
            .HasOne(p => p.Employee)
            .WithMany(d => d.Documents)
            .HasForeignKey(p => p.EmployeeId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<EndpointEntity>()
            .HasIndex(e => new { e.MenuId, e.Code, e.HttpType })
            .IsUnique();


    }
}
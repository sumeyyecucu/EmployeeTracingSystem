using EmployeeTracing.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace EmployeeTracing.Persistence;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<EmployeeTracingDbContext>
{
    public EmployeeTracingDbContext CreateDbContext(string[] args)
    {
        DbContextOptionsBuilder<EmployeeTracingDbContext> optionsBuilder = new();
        optionsBuilder.UseNpgsql(Configuration.GetConnectionString);
        return new EmployeeTracingDbContext(optionsBuilder.Options);
    }
}
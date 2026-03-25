using EmployeeTracing.Application.Repositories.EmployeeRepo;
using EmployeeTracing.Domain.Entities;
using EmployeeTracing.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace EmployeeTracing.Persistence.Repositories.EmployeeRepo;

public class EmployeeReadRepo : ReadRepo<EmployeeEntity> , IEmployeeReadRepo
{
    public EmployeeReadRepo(EmployeeTracingDbContext context) : base(context)
    {
    }

    public async Task<EmployeeEntity?> GetWithIncludesAsync(Guid id)
    {
        return await Table
            .Include(e => e.Department)
            .Include(e => e.Documents)
            .FirstOrDefaultAsync(e => e.Id == id);
    }

   
    
}
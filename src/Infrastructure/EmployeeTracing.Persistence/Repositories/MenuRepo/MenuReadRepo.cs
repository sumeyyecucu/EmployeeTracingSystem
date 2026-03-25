using EmployeeTracing.Application.Repositories.MenuRepo;
using EmployeeTracing.Domain.Entities;
using EmployeeTracing.Persistence.Context;

namespace EmployeeTracing.Persistence.Repositories.MenuRepo;

public class MenuReadRepo :  ReadRepo<MenuEntity>, IMenuReadRepo
{
    public MenuReadRepo(EmployeeTracingDbContext context) : base(context)
    {
    }
}
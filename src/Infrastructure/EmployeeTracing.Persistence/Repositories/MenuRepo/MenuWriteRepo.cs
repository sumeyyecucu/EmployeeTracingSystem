using EmployeeTracing.Application.Repositories.MenuRepo;
using EmployeeTracing.Domain.Entities;
using EmployeeTracing.Persistence.Context;

namespace EmployeeTracing.Persistence.Repositories.MenuRepo;

public class MenuWriteRepo :  WriteRepo<MenuEntity>, IMenuWriteRepo
{
    public MenuWriteRepo(EmployeeTracingDbContext context) : base(context)
    {
    }
}
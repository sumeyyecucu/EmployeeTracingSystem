using EmployeeTracing.Application.Repositories.LeaveRepo;
using EmployeeTracing.Domain.Entities;
using EmployeeTracing.Persistence.Context;

namespace EmployeeTracing.Persistence.Repositories.LeaveRepo;

public class LeaveReadRepo : ReadRepo<LeaveEntity> , ILeaveReadRepo
{
    public LeaveReadRepo(EmployeeTracingDbContext context) : base(context)
    {
    }
}
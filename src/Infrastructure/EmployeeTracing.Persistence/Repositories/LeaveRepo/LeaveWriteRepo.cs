using EmployeeTracing.Application.Repositories.LeaveRepo;
using EmployeeTracing.Domain.Entities;
using EmployeeTracing.Persistence.Context;

namespace EmployeeTracing.Persistence.Repositories.LeaveRepo;

public class LeaveWriteRepo : WriteRepo<LeaveEntity> , ILeaveWriteRepo
{
    public LeaveWriteRepo(EmployeeTracingDbContext context) : base(context)
    {
    }
}
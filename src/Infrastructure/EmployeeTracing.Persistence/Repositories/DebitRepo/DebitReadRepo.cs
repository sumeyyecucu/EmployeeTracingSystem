using EmployeeTracing.Application.Repositories.DebitRepo;
using EmployeeTracing.Domain.Entities;
using EmployeeTracing.Persistence.Context;

namespace EmployeeTracing.Persistence.Repositories.DebitRepo;

public class DebitReadRepo : ReadRepo<DebitEntity> , IDebitReadRepo
{
    public DebitReadRepo(EmployeeTracingDbContext context) : base(context)
    {
    }
}
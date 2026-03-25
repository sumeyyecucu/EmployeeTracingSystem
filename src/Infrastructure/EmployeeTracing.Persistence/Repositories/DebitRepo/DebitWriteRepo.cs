using EmployeeTracing.Application.Repositories.DebitRepo;
using EmployeeTracing.Domain.Entities;
using EmployeeTracing.Persistence.Context;

namespace EmployeeTracing.Persistence.Repositories.DebitRepo;

public class DebitWriteRepo : WriteRepo<DebitEntity>, IDebitWriteRepo
{
    public DebitWriteRepo(EmployeeTracingDbContext context) : base(context)
    {
    }
}
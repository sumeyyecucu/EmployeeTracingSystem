using EmployeeTracing.Application.Repositories.UserRepo;
using EmployeeTracing.Domain.Entities;
using EmployeeTracing.Persistence.Context;

namespace EmployeeTracing.Persistence.Repositories.UserRepo;

public class UserWriteRepo : WriteRepo<UserEntity> , IUserWriteRepo
{
    public UserWriteRepo(EmployeeTracingDbContext context) : base(context)
    {
    }
}
using EmployeeTracing.Application.Repositories.UserRepo;
using EmployeeTracing.Domain.Entities;
using EmployeeTracing.Persistence.Context;

namespace EmployeeTracing.Persistence.Repositories.UserRepo;

public class UserReadRepo : ReadRepo<UserEntity> , IUserReadRepo
{
    public UserReadRepo(EmployeeTracingDbContext context) : base(context)
    {
    }
}
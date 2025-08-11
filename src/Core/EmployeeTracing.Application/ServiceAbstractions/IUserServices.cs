using EmployeeTracing.Application.RequestDtos.User;

namespace EmployeeTracing.Application.ServiceAbstractions;

public interface IUserServices 
{
    Task<CreateUserResponse> CreateAsync(CreateUser model);
    
}
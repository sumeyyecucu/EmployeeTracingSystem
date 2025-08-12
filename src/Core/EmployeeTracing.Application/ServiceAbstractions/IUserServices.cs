using EmployeeTracing.Application.RequestDtos.User;
using EmployeeTracing.Domain.Entities;

namespace EmployeeTracing.Application.ServiceAbstractions;

public interface IUserServices 
{
    Task<CreateUserResponse> CreateAsync(CreateUser model);
    Task UpdateRefreshToken(string refreshToken, AppUser user ,DateTime accessTokenDate, int timeAmountOnAccessToken);

}
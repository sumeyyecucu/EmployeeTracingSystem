using EmployeeTracing.Application.Features.Queries.AppUser.GetUserById;
using EmployeeTracing.Application.RequestDtos.User;
using EmployeeTracing.Domain.Entities;

namespace EmployeeTracing.Application.ServiceAbstractions;

public interface IUserServices 
{
    Task<CreateUserResponse> CreateAsync(CreateUser model);
    Task UpdateRefreshToken(string refreshToken, AppUser user ,DateTime accessTokenDate, int timeAmountOnAccessToken);
    Task<List<ListUser>> GetAllUser();
    Task<GetUser> GetUserById(string id);
    Task AssignRoleToAsync(string userId, string[] roles);
    Task<string[]> GetRolesToUser(string userId);
    int GetTotalUsersCount { get; }

}
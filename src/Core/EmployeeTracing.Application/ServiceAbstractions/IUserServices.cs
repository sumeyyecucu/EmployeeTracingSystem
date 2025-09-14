using EmployeeTracing.Application.Dtos.User.Create;
using EmployeeTracing.Application.Dtos.User.Get;
using EmployeeTracing.Application.Dtos.User.Update;
using EmployeeTracing.Application.Features.Commands.AppUser.DeleteUser;
using EmployeeTracing.Application.Features.Commands.AppUser.UpdateUser;
using EmployeeTracing.Application.Features.Queries.AppUser.GetUserById;
using EmployeeTracing.Application.RequestDtos.User;
using EmployeeTracing.Domain.Entities;

namespace EmployeeTracing.Application.ServiceAbstractions;

public interface IUserServices 
{
    Task<CreateUserResponse> CreateAsync(CreateUser model);
    Task UpdateAsync(UpdateUser model);
    Task DeleteAsync(string userId);
    Task UpdateRefreshToken(string refreshToken, AppUser user ,DateTime accessTokenDate, int timeAmountOnAccessToken);
    Task<List<ListUser>> GetAllUser();
    Task<GetUser> GetUserById(string id);
    Task AssignRoleToAsync(string userId, string[] roles);
    Task<string[]> GetRolesToUser(string userId);
    int GetTotalUsersCount { get; }
    Task<bool> ChangePasswordAsync(string userId, string oldPassword, string newPassword);
    Task<bool> HasRolePermissionToEndpointAsync(string userId, string code);

}
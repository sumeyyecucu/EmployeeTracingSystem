using EmployeeTracing.Application.Exceptions;
using EmployeeTracing.Application.RequestDtos.User;
using EmployeeTracing.Application.ServiceAbstractions;
using EmployeeTracing.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EmployeeTracing.Persistence.Services;

public class UserServices : IUserServices
{
    private readonly UserManager<AppUser> _userManager;

    public UserServices(UserManager<AppUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<CreateUserResponse> CreateAsync(CreateUser model)
    {
        AppUser user = AppUser.Create(
            Guid.NewGuid().ToString(),
            model.NameSurname,
            model.Email,
            model.Email,
            model.PhoneNumber,
            model.State,
            model.DepartmentId);
        var result = await _userManager.CreateAsync(user, model.Password);
        CreateUserResponse response = new CreateUserResponse() { Succeeded = result.Succeeded };
        if (result.Succeeded)
        {
            response.Message = "Successfully created user";
        }
        else
        {
            foreach (var error in result.Errors)
                response.Message += $"{error.Code}-{error.Description} <br>";
        }

        return response;
    }

    public async Task UpdateRefreshToken(string refreshToken, AppUser user,DateTime accessTokenDate,int timeAmountOnAccessToken)
    {
        if (user != null)
        {
            user.RefreshToken = refreshToken;
            user.RefreshTokenExpirationDate = accessTokenDate.AddMinutes(timeAmountOnAccessToken);
            await _userManager.UpdateAsync(user);
        }
        else throw new NotFoundUserException();

    }

    public async Task<List<ListUser>> GetAllUser()
    {
       var users = await _userManager.Users.ToListAsync();
        return users.Select(user => new ListUser()
       {
           Id = user.Id,
           NameSurname = user.NameSurname,
           Email = user.Email,
           PhoneNumber = user.PhoneNumber,
           Username = user.UserName
       }).ToList();
    }

    public async Task<GetUser> GetUserById(string id)
    {
        var user =  await _userManager.Users.SingleOrDefaultAsync(u => u.Id == id);
        if (user == null)
            throw new NotFoundUserException();
        return new GetUser()
        {
            Id = user.Id,
            Name = user.NameSurname,
            Email = user.Email,
            Department = user.Department?.DepartmentName,
            Phone = user.PhoneNumber,
        };
    }

    public async Task AssignRoleToAsync(string userId, string[] roles)
    {
        AppUser? user = await _userManager.FindByIdAsync(userId);
        if (user != null)
        {
            var userRoles = await _userManager.GetRolesAsync(user);
            await _userManager.RemoveFromRolesAsync(user, userRoles);
            await _userManager.AddToRolesAsync(user, roles);
        }
    }

    public async Task<string[]> GetRolesToUser(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user != null)
        {
            var roles = await _userManager.GetRolesAsync(user);
            return roles.ToArray();
        }
        
        throw new NotFoundUserException();
        
       
    }



    public int GetTotalUsersCount => _userManager.Users.Count();
}
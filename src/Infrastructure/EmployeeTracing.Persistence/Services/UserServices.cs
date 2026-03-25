using EmployeeTracing.Application.Dtos.User.Create;
using EmployeeTracing.Application.Dtos.User.Get;
using EmployeeTracing.Application.Dtos.User.Update;
using EmployeeTracing.Application.Exceptions;
using EmployeeTracing.Application.Repositories.EndpointRepo;
using EmployeeTracing.Application.RequestDtos.User;
using EmployeeTracing.Application.ServiceAbstractions;
using EmployeeTracing.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EmployeeTracing.Persistence.Services;

public class UserServices : IUserServices
{
    private readonly UserManager<AppUser> _userManager;
    private readonly IEndpointReadRepo _endpointReadRepo;

    public UserServices(UserManager<AppUser> userManager, IEndpointReadRepo endpointReadRepo)
    {
        _userManager = userManager;
        _endpointReadRepo = endpointReadRepo;
    }

    public async Task<CreateUserResponse> CreateAsync(CreateUser model)
    {
        model.Id = Guid.NewGuid().ToString();
        AppUser user = AppUser.Create(
            model.Id,
            model.NameSurname,
            model.Email,
            model.Email,
            model.PhoneNumber,
            model.State,
            model.DepartmentId);
        if (model is null) throw new ArgumentNullException(nameof(model));

       
        if (string.IsNullOrWhiteSpace(model.Password) || string.IsNullOrWhiteSpace(model.ConfirmPassword))
            return new CreateUserResponse { Succeeded = false, Message = "Password and confirmed password are required." };

        if (!string.Equals(model.Password, model.ConfirmPassword, StringComparison.Ordinal))
            return new CreateUserResponse { Succeeded = false, Message = "Password and confirmed password do not match." };
        
        var result = await _userManager.CreateAsync(user, model.Password);
        CreateUserResponse response = new CreateUserResponse() { Succeeded = result.Succeeded };
        if (result.Succeeded)
        { 
            response.Message = "Successfully created user";
        }
        else
        {
            var sb = new System.Text.StringBuilder();
            foreach (var error in result.Errors)
                sb.AppendLine($"{error.Code}: {error.Description}");
        }

        return response;
    }

    public async Task UpdateAsync(UpdateUser model)
    {
        var user = await _userManager.FindByIdAsync(model.Id);
        if (user == null)
            throw new NotFoundUserException("Kullanıcı bulunamadı!");
        user.Update(model.NameSurname, model.UserName, model.Email, model.PhoneNumber,model.DepartmentId);
        var result = await _userManager.UpdateAsync(user);
        if(!result.Succeeded)
            throw new Exception(string.Join(", ", result.Errors.Select(e => e.Description)));
        
    }

    public async Task DeleteAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
            throw new NotFoundUserException("Kullanıcı bulunamadı");
        await _userManager.DeleteAsync(user);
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
       var users = await _userManager.Users.
           Include(user=>user.Department).ToListAsync();
        return users.Select(user => new ListUser()
       {
           Id = user.Id,
           NameSurname = user.NameSurname,
           Email = user.Email,
           PhoneNumber = user.PhoneNumber,
           DepartmentName = user.Department?.DepartmentName,
           DepartmentId = user.DepartmentId
       }).ToList();
    }

    public async Task<GetUser> GetUserById(string id)
    {
        var user =  await _userManager.Users.Include(user => user.Department).SingleOrDefaultAsync(u => u.Id == id);
        if (user == null)
            throw new NotFoundUserException();
        return new GetUser()
        {
            Id = user.Id,
            Name = user.NameSurname,
            Email = user.Email,
            DepartmentName = user.Department?.DepartmentName,
            DepartmentId = user.DepartmentId,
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
    
    public async Task<bool> ChangePasswordAsync(string userId, string oldPassword, string newPassword)
    {
        AppUser? user= await _userManager.FindByIdAsync(userId);
        if(user == null)
            throw new NotFoundUserException("Kullanıcı bulunamadı!");
        await _userManager.ChangePasswordAsync(user,oldPassword,newPassword);
        return true;
    }

    public async Task<bool> HasRolePermissionToEndpointAsync(string userId, string code)
    {
        var userRoles = await GetRolesToUser(userId);
        if(!userRoles.Any())
            return false;
        EndpointEntity? endpoint = await _endpointReadRepo.Table.Include
            (e => e.Roles).FirstOrDefaultAsync(x =>x.Code == code);
        if(endpoint == null)
            return false;
        var endpointRoles = endpoint.Roles.Select(r => r.Name);
        foreach (var role in userRoles)
        {
            foreach (var roleRole in endpointRoles)
                if (role == roleRole)
                    return true;
        }

        return false;
    }
}
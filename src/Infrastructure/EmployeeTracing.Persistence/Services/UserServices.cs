using EmployeeTracing.Application.Exceptions;
using EmployeeTracing.Application.RequestDtos.User;
using EmployeeTracing.Application.ServiceAbstractions;
using EmployeeTracing.Domain.Entities;
using Microsoft.AspNetCore.Identity;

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
}
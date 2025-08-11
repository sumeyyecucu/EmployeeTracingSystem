using EmployeeTracing.Application.Exceptions;
using EmployeeTracing.Application.Features.Commands.User.LoginUser;
using EmployeeTracing.Application.RequestDtos.Token;
using EmployeeTracing.Application.ServiceAbstractions;
using EmployeeTracing.Application.ServiceAbstractions.Token;
using EmployeeTracing.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace EmployeeTracing.Persistence.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<AppUser> _userManager;
    private readonly SignInManager<AppUser> _signInManager;
    private readonly ITokenHandler  _tokenHandler;

    public async Task<TokenDto> LoginAsync(string userNameOrEmail, string password, int minutesToExpire)
    {
        AppUser user = await  _userManager.FindByNameAsync(userNameOrEmail);
        if (user == null)
        {
            user = await _userManager.FindByEmailAsync(userNameOrEmail);
        }

        if (user == null)
        {
            throw new NotFoundUserException();
        }
        SignInResult signInResult = await _signInManager.PasswordSignInAsync(user, password, false, false);
        if (signInResult.Succeeded)
        {
            TokenDto token= _tokenHandler.CreateAccessToken(minutesToExpire);
            return token;
        }

        throw new UnauthorizedAccessException();
    }
}
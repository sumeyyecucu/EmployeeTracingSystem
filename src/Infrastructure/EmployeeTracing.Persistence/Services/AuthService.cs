using EmployeeTracing.Application.Dtos.Token;
using EmployeeTracing.Application.Exceptions;
using EmployeeTracing.Application.ServiceAbstractions;
using EmployeeTracing.Application.ServiceAbstractions.Token;
using EmployeeTracing.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EmployeeTracing.Persistence.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<AppUser> _userManager;
    private readonly SignInManager<AppUser> _signInManager;
    private readonly ITokenHandler  _tokenHandler;
    private readonly IUserServices _userServices;
    public AuthService(ITokenHandler tokenHandler, SignInManager<AppUser> signInManager, UserManager<AppUser> userManager, IUserServices userServices)
    {
        _tokenHandler = tokenHandler;
        _signInManager = signInManager;
        _userManager = userManager;
        _userServices = userServices;
    }

   

    public async Task<TokenDto?> LoginAsync(string userNameOrEmail, string password, int minutesToExpire)
    {
        
        var user = await _userManager.FindByNameAsync(userNameOrEmail)
                   ?? await _userManager.FindByEmailAsync(userNameOrEmail);

        if (user is null)
            return null;
        var roles = await _userManager.GetRolesAsync(user);

        var signInResult = await _signInManager.PasswordSignInAsync(user, password, false, false);

        if (!signInResult.Succeeded)
            return null;

        var token = _tokenHandler.CreateAccessToken(minutesToExpire, user);
        await _userServices.UpdateRefreshToken(token.RefreshToken, user, token.Expiration, 5);
        return token;
    }

    public async Task<TokenDto> LoginRefreshTokenAsync(string refreshToken)
    {
        AppUser user = await _userManager.Users.FirstOrDefaultAsync(u => u.RefreshToken == refreshToken);
        if (user != null && user.RefreshTokenExpirationDate > DateTime.UtcNow)
        {
            var roles = await _userManager.GetRolesAsync(user);
            TokenDto token = _tokenHandler.CreateAccessToken(15,user);
            await _userServices.UpdateRefreshToken(token.RefreshToken, user, token.Expiration, 5);
            return token;
        }
        else
        {
            throw new NotFoundUserException();
        }

    }

    public async Task LogoutAsync()
    {
        await _signInManager.SignOutAsync();
    }
}
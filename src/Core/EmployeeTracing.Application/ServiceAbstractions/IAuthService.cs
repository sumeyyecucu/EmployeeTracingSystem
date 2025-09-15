using EmployeeTracing.Application.Dtos.Token;

namespace EmployeeTracing.Application.ServiceAbstractions;

public interface IAuthService
{
    Task<TokenDto> LoginAsync(string usernameOrEmail, string password, int minutesToExpire);
    Task<TokenDto> LoginRefreshTokenAsync(string refreshToken);
    Task LogoutAsync();
}
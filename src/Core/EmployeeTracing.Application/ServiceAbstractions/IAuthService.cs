using EmployeeTracing.Application.RequestDtos.Token;

namespace EmployeeTracing.Application.ServiceAbstractions;

public interface IAuthService
{
    Task<TokenDto> LoginAsync(string usernameOrEmail, string password, int minutesToExpire);
}
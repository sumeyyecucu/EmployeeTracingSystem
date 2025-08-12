using EmployeeTracing.Application.RequestDtos.Token;

namespace EmployeeTracing.Application.ServiceAbstractions.Token;

public interface ITokenHandler
{
    TokenDto CreateAccessToken(int minutes);
    string CreateRefreshToken();
    
    
}
using EmployeeTracing.Application.Dtos.Token;
using EmployeeTracing.Domain.Entities;

namespace EmployeeTracing.Application.ServiceAbstractions.Token;

public interface ITokenHandler
{
    TokenDto CreateAccessToken(int minutes, AppUser user);
    string CreateRefreshToken();
    
    
}
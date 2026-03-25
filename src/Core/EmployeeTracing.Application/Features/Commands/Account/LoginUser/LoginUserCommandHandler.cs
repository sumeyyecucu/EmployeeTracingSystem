using EmployeeTracing.Application.ServiceAbstractions;
using MediatR;

namespace EmployeeTracing.Application.Features.Commands.Account.LoginUser;

public class LoginUserCommandHandler : IRequestHandler<LoginUserCommandRequest, LoginUserCommandResponse>
{
   private readonly IAuthService _authService;

   public LoginUserCommandHandler(IAuthService authService)
   {
       _authService = authService;
   }
   public async Task<LoginUserCommandResponse> Handle(LoginUserCommandRequest request, CancellationToken ct)
   {
       var token = await _authService.LoginAsync(request.UserNameOrEmail, request.Password, 15);

       if (token is null)
           return new LoginUserCommandResponse { IsSuccess = false, Message = "Kullanıcı adı veya şifre hatalı." };

       return new LoginUserCommandResponse { IsSuccess = true, Token = token };
    }

       
    }

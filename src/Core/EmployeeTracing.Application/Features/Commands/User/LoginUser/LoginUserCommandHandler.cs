using EmployeeTracing.Application.Exceptions;
using EmployeeTracing.Application.RequestDtos.Token;
using EmployeeTracing.Application.ServiceAbstractions;
using EmployeeTracing.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace EmployeeTracing.Application.Features.Commands.User.LoginUser;

public class LoginUserCommandHandler : IRequestHandler<LoginUserCommandRequest, LoginUserCommandResponse>
{
   private readonly IAuthService _authService;

   public LoginUserCommandHandler(IAuthService authService)
   {
       _authService = authService;
   }

   public async Task<LoginUserCommandResponse> Handle(LoginUserCommandRequest request, CancellationToken cancellationToken)
    {
       var token = await _authService.LoginAsync(request.UserNameOrEmail, request.Password,15);
       return new LoginUserCommandSuccessResponse()
       {
           Token = token
       };
       
    }
}
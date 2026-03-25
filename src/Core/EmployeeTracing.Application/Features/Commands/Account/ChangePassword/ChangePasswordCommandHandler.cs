using EmployeeTracing.Application.ServiceAbstractions;
using MediatR;

namespace EmployeeTracing.Application.Features.Commands.Account.ChangePassword;

public class ChangePasswordCommandHandler : IRequestHandler<ChangePasswordCommandRequest, ChangePasswordCommandResponse>
{
    private readonly IUserServices _userServices;

    public ChangePasswordCommandHandler(IUserServices userServices)
    {
        _userServices = userServices;
    }

    public async Task<ChangePasswordCommandResponse> Handle(ChangePasswordCommandRequest request, CancellationToken cancellationToken)
    {
        if(request.UserId == null && request.OldPassword == null && request.NewPassword == null)
            throw new ArgumentException("Both userId and oldPassword and newPassword are required");
        await _userServices.ChangePasswordAsync(request.UserId, request.OldPassword, request.NewPassword);
        return new ChangePasswordCommandResponse()
        {
            Success = true,
            Message = "Şifre başarıyla değiştirildi!"
        };
    }
}
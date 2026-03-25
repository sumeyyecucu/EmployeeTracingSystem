using EmployeeTracing.Application.ServiceAbstractions;
using MediatR;
using Microsoft.AspNetCore.Identity;


namespace EmployeeTracing.Application.Features.Commands.AppUser.DeleteUser;

public class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommandRequest>
{
    private readonly IUserServices _userServices;

    public DeleteUserCommandHandler(IUserServices userServices)
    {
        _userServices = userServices;
    }

    public async Task Handle(DeleteUserCommandRequest request, CancellationToken cancellationToken)
    {
        await _userServices.DeleteAsync(request.UserId);

    }
}
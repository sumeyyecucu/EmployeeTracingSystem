using EmployeeTracing.Application.RequestDtos.User;
using EmployeeTracing.Application.ServiceAbstractions;
using EmployeeTracing.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;

namespace EmployeeTracing.Application.Features.Commands.User.CreateUser;

public class CreateUserCommandHandler : IRequestHandler<CreateUserCommandRequest, CreateUserCommandResponse>
{
    private readonly IUserServices _userServices;

    public CreateUserCommandHandler(IUserServices userServices)
    {
        _userServices = userServices;

    }

    public async Task<CreateUserCommandResponse> Handle(CreateUserCommandRequest request,
        CancellationToken cancellationToken)
    {
        CreateUserResponse response = await _userServices.CreateAsync(new()
        {
            NameSurname = request.NameSurname,
            Email = request.Email,
            DepartmentId = request.DepartmentId,
            PhoneNumber = request.PhoneNumber,
            State = request.State,
            Password = request.Password,
            ConfirmPassword = request.ConfirmPassword,

        });
        return new CreateUserCommandResponse()
        {
            Succeeded = response.Succeeded,
            Message = response.Message
        };

    }
}
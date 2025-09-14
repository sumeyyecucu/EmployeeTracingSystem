using EmployeeTracing.Application.Dtos.User.Create;
using EmployeeTracing.Application.Exceptions;
using EmployeeTracing.Application.RequestDtos.User;
using EmployeeTracing.Application.ServiceAbstractions;
using MediatR;

namespace EmployeeTracing.Application.Features.Commands.AppUser.CreateUser;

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
        var users = await _userServices.GetAllUser();
        foreach (var user in users)
        {
            if(user.Email == request.Email)
                throw new DuplicateException("This email is already created");
            if(user.PhoneNumber == request.PhoneNumber)
                throw new DuplicateException("This phone is already created");
        }
        if(!request.PhoneNumber.StartsWith("0") && (request.PhoneNumber.Length>=11 || request.PhoneNumber.Length<= 14))
            throw new Exception("Phone number must start with 0 and its length must between 11 and 14");
       
        CreateUserResponse response = await _userServices.CreateAsync(new Dtos.User.Create.CreateUser()
        {
            NameSurname = request.NameSurname,
            Email = request.Email,
            Password = request.Password,
            ConfirmPassword = request.ConfirmPassword,
            PhoneNumber = request.PhoneNumber,
            DepartmentId = request.DepartmentId,
            
        });
        return new CreateUserCommandResponse()
        {
            Succeeded = response.Succeeded,
            Message = response.Message
        };

    }
}
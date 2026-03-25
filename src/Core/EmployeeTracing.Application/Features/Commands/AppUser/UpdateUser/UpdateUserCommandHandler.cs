using EmployeeTracing.Application.Exceptions;
using EmployeeTracing.Application.ServiceAbstractions;
using MediatR;

namespace EmployeeTracing.Application.Features.Commands.AppUser.UpdateUser;

public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommandRequest, UpdateUserCommandResponse>
{
    private readonly IUserServices _userServices;

    public UpdateUserCommandHandler(IUserServices userServices)
    {
        _userServices = userServices;
    }

    public async Task<UpdateUserCommandResponse> Handle(UpdateUserCommandRequest request,
        CancellationToken cancellationToken)
    {
        var users = await _userServices.GetAllUser();
        foreach (var user in users)
        {
            if(user.Id!= request.Id && user.Email == request.Email)
                throw new DuplicateException("This email is already created");
            if(user.Id!= request.Id && user.PhoneNumber == request.PhoneNumber)
                throw new DuplicateException("This phone is already created");
        }
        if (!request.PhoneNumber.StartsWith("05") || request.PhoneNumber.Length != 11)
            throw new Exception("Phone number must start with 05 and its length must be 11");
        
        await _userServices.UpdateAsync(new Dtos.User.Update.UpdateUser()
        {
            Id = request.Id,
            Email = request.Email,
            DepartmentId = request.DepartmentId,
            NameSurname = request.NameSurname,
            PhoneNumber = request.PhoneNumber,
            UserName = request.UserName
        });
        return new UpdateUserCommandResponse()
        {
            Success = true,
            Message = "User Updated Successfully"
        };

    }
}
using EmployeeTracing.Application.Features.Employee.Commands.CreateEmployee;
using EmployeeTracing.Application.Repositories.EmployeeRepo;
using EmployeeTracing.Domain.Entities;
using MediatR;

namespace EmployeeTracing.Application.Features.Commands.Employee.CreateEmployee;

public class CreateEmployeeCommandHandler : IRequestHandler<CreateEmployeeCommandRequest, CreateEmployeeCommandResponse>
{
    private readonly IEmployeeWriteRepo _employeeWriteRepo;

    public CreateEmployeeCommandHandler(IEmployeeWriteRepo employeeWriteRepo)
    {
        _employeeWriteRepo = employeeWriteRepo;
    }

    public async Task<CreateEmployeeCommandResponse> Handle(CreateEmployeeCommandRequest request,
        CancellationToken cancellationToken)
    {
        var id = request.Id == Guid.Empty ? Guid.NewGuid() : request.Id;
        var newEmployee = EmployeeEntity.Create(
            id,
            request.NameSurname,
            request.Email,
            request.Phone,
            request.Address,
            request.Title,
            request.HireDate,
            request.TerminationDate,
            request.IsStudent,
            request.IsStillWorking,
            request.University,
            request.Major,
            request.Grade,
            request.GraduationDate,
            request.DepartmentId);

        await _employeeWriteRepo.AddAsync(newEmployee);
        await _employeeWriteRepo.SaveAsync();
        return new CreateEmployeeCommandResponse()
        {
           EmployeeId = id
        };
    }
}
        
     
     

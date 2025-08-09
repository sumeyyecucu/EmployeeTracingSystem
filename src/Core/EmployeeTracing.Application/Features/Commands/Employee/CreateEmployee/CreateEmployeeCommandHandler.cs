using EmployeeTracing.Application.Repositories.EmployeeRepo;
using EmployeeTracing.Domain.Entities;
using MediatR;

namespace EmployeeTracing.Application.Features.Employee.Commands.CreateEmployee;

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
        var newEmployee = EmployeeEntity.Create(
            Guid.NewGuid(),
            request.NameSurname,
            request.Email,
            request.Phone,
            request.Address,
            request.Title,
            request.HireDate,
            request.TerminationDate,
            request.IsStudent,
            request.University,
            request.Major,
            request.DepartmentId);

        await _employeeWriteRepo.AddAsync(newEmployee);
        await _employeeWriteRepo.SaveAsync();
        return new CreateEmployeeCommandResponse()
        {
            Success = true,
        };
    }
}
        
     
     

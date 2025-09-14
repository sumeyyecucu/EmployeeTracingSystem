using EmployeeTracing.Application.Exceptions;
using EmployeeTracing.Application.Features.Employee.Commands.CreateEmployee;
using EmployeeTracing.Application.Repositories.EmployeeRepo;
using EmployeeTracing.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EmployeeTracing.Application.Features.Commands.Employee.CreateEmployee;

public class CreateEmployeeCommandHandler : IRequestHandler<CreateEmployeeCommandRequest, CreateEmployeeCommandResponse>
{
    private readonly IEmployeeWriteRepo _employeeWriteRepo;
    private readonly IEmployeeReadRepo _employeeReadRepo;

    public CreateEmployeeCommandHandler(IEmployeeWriteRepo employeeWriteRepo, IEmployeeReadRepo employeeReadRepo)
    {
        _employeeWriteRepo = employeeWriteRepo;
        _employeeReadRepo = employeeReadRepo;
    }

    public async Task<CreateEmployeeCommandResponse> Handle(CreateEmployeeCommandRequest request,
        CancellationToken cancellationToken)
    {
        var employees = await _employeeReadRepo.GetAll().ToListAsync();
        foreach (var employee in employees)
        {
            if(employee.Email == request.Email)
                throw new DuplicateException("This email is already created");
            if(employee.Phone == request.Phone)
                throw new DuplicateException("This phone is already created");
        }
        if(!request.Phone.StartsWith("0") && (request.Phone.Length>=11 || request.Phone.Length<= 14))
            throw new Exception("Phone number must start with 0 and its length must between 11 and 14");
        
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
        
     
     

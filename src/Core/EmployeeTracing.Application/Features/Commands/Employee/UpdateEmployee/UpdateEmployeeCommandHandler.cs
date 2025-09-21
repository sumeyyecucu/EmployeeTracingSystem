using EmployeeTracing.Application.Exceptions;
using EmployeeTracing.Application.Repositories.DocumentRepo;
using EmployeeTracing.Application.Repositories.EmployeeRepo;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EmployeeTracing.Application.Features.Commands.Employee.UpdateEmployee;

public class UpdateEmployeeCommandHandler : IRequestHandler<UpdateEmployeeCommandRequest,UpdateEmployeeCommandResponse>
{
    private readonly IEmployeeReadRepo _employeeReadRepo;
    private readonly IEmployeeWriteRepo _employeeWriteRepo;
    private readonly IDocumentWriteRepo _documentWriteRepo;

    public UpdateEmployeeCommandHandler(IEmployeeReadRepo employeeReadRepo, IEmployeeWriteRepo employeeWriteRepo, IDocumentWriteRepo documentWriteRepo)
    {
        _employeeReadRepo = employeeReadRepo;
        _employeeWriteRepo = employeeWriteRepo;
        _documentWriteRepo = documentWriteRepo;
    }

    public async Task<UpdateEmployeeCommandResponse> Handle(UpdateEmployeeCommandRequest request, CancellationToken cancellationToken)
    {
        var employees = await _employeeReadRepo.GetAll().ToListAsync();
        foreach (var employee in employees)
        {
            if(employee.Id!= request.Id && employee.Email == request.Email)
                throw new DuplicateException("This email is already created");
            if(employee.Id!= request.Id && employee.Phone == request.Phone)
                throw new DuplicateException("This phone is already created");
        }
       
        if (!request.Phone.StartsWith("05") || request.Phone.Length != 11)
            throw new Exception("Phone number must start with 05 and its length must be 11");

        
        var entity = await _employeeReadRepo.GetWithIncludesAsync(request.Id);
        if (entity == null)
        {
            throw new NullReferenceException("Entity not found");
        }
        entity.Update(request.NameSurname,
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

        _employeeWriteRepo.Update(entity);
        await _employeeWriteRepo.SaveAsync();
        return new UpdateEmployeeCommandResponse()
        {
            Id = entity.Id,
        };
    }
}
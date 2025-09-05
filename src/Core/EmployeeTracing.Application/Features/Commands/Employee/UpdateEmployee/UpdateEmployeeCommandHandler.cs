using EmployeeTracing.Application.Repositories.DocumentRepo;
using EmployeeTracing.Application.Repositories.EmployeeRepo;
using MediatR;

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
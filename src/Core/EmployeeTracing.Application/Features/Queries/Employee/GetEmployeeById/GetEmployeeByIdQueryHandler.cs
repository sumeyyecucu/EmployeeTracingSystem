using EmployeeTracing.Application.Exceptions;
using EmployeeTracing.Application.Features.Commands.Employee.UpdateEmployee;
using EmployeeTracing.Application.Repositories.EmployeeRepo;
using EmployeeTracing.Domain.Entities;
using MediatR;

namespace EmployeeTracing.Application.Features.Queries.Employee.GetEmployeeById;

public class GetEmployeeByIdQueryHandler :  IRequestHandler<GetEmployeeByIdQueryRequest, GetEmployeeByIdQueryResponse>
{
    private readonly IEmployeeReadRepo _employeeReadRepo;

    public GetEmployeeByIdQueryHandler(IEmployeeReadRepo employeeReadRepo)
    {
        _employeeReadRepo = employeeReadRepo;
    }

    public async Task<GetEmployeeByIdQueryResponse> Handle(GetEmployeeByIdQueryRequest request, CancellationToken ct)
    {
        if (request is null) throw new ArgumentNullException(nameof(request));
        if (request.Id == Guid.Empty) throw new ArgumentException("Id boş olamaz", nameof(request.Id));

        var employee = await _employeeReadRepo.GetWithIncludesAsync(request.Id);
        if (employee is null)
            throw new NotFoundUserException($"Employee not found: {request.Id}");

        var response = new GetEmployeeByIdQueryResponse()
        {
            Id = employee.Id,
            NameSurname = employee.NameSurname,
            Email = employee.Email,
            Phone = employee.Phone,
            DepartmentName = employee.Department?.DepartmentName, // null-safe
            DepartmentId = employee.Department.Id,
            Address = employee.Address,
            Title = employee.Title,
            HireDate = employee.HireDate,
            TerminationDate = employee.TerminationDate,
            IsStillWorking = employee.IsStillWorking,
            IsStudent = employee.IsStudent,
            University = employee.University,
            Major = employee.Major,
            Grade = employee.Grade,
            GraduationDate = employee.GraduationDate,
            Documents = employee.Documents.Select(e=> new DocumentDto
            {
                Id = e.Id,
                Title = e.Title,
                OriginalFileName = e.OriginalFileName,
                Url = e.FilePath,
            }).ToList()
        };

        return response;
    }

}
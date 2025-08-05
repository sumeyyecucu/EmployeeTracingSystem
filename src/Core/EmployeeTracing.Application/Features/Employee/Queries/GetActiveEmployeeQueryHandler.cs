using EmployeeTracing.Application.Repositories.EmployeeRepo;
using EmployeeTracing.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EmployeeTracing.Application.Features.Employee.Queries;

public class
    GetActiveEmployeeQueryHandler : IRequestHandler<GetActiveEmployeeQueryRequest, List<GetActiveEmployeeQueryResponse>>
{
    private readonly IEmployeeReadRepo _employeeReadRepo;

    public GetActiveEmployeeQueryHandler(IEmployeeReadRepo employeeReadRepo)
    {
        _employeeReadRepo = employeeReadRepo;
    }

    public Task<List<GetActiveEmployeeQueryResponse>> Handle(GetActiveEmployeeQueryRequest request,
        CancellationToken cancellationToken)
    {
        var employees = _employeeReadRepo.GetAll();
        var now = DateTimeOffset.UtcNow;
        if (request.IsActive)
        {
            employees = employees.Where(e => e.TerminationDate >= now || e.TerminationDate == null);
        }
        else
        {
            employees = employees.Where(e => e.TerminationDate < now);
        }

        return employees
            .Select(e => new GetActiveEmployeeQueryResponse
            {
                Address = e.Address,
                Title = e.Title,
                HireDate = e.HireDate,
                TerminationDate = e.TerminationDate,
                IsStudent = e.IsStudent,
                University = e.University,
                Major = e.Major
            }).ToListAsync(cancellationToken);
    }
}
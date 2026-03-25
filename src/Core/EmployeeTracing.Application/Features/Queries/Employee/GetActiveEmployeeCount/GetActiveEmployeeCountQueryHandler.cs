using EmployeeTracing.Application.Repositories.EmployeeRepo;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EmployeeTracing.Application.Features.Queries.Employee.GetActiveEmployeeCount;

public class GetActiveEmployeeCountQueryHandler : IRequestHandler<GetActiveEmployeeCountQueryRequest, GetActiveEmployeeCountQueryResponse>
{
    private readonly IEmployeeReadRepo _employeeReadRepo;

    public GetActiveEmployeeCountQueryHandler(IEmployeeReadRepo employeeReadRepo)
    {
        _employeeReadRepo = employeeReadRepo;
    }

    public async Task<GetActiveEmployeeCountQueryResponse> Handle(GetActiveEmployeeCountQueryRequest request, CancellationToken cancellationToken)
    {
        var activeEmployee = await _employeeReadRepo.GetAll()
            .Where(employee => employee.TerminationDate == null || employee.TerminationDate > DateTime.Now)
            .ToListAsync();
        var activeEmployeeCount = activeEmployee.Count;
        return new()
        {
            ActiveEmployeeCount = activeEmployeeCount
        };
    }
}
using EmployeeTracing.Application.Features.Queries.Debit.GetAllDebits;
using EmployeeTracing.Application.Repositories.EmployeeRepo;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EmployeeTracing.Application.Features.Queries.Employee.GetAllEmployee;

public class GetAllEmployeeQueryHandler : IRequestHandler<GetAllEmployeeQueryRequest, List<GetAllEmployeeQueryResponse>>
{
    private readonly IEmployeeReadRepo _employeeReadRepo;

    public GetAllEmployeeQueryHandler(IEmployeeReadRepo employeeReadRepo)
    {
        _employeeReadRepo = employeeReadRepo;
    }

    public async Task<List<GetAllEmployeeQueryResponse>> Handle(GetAllEmployeeQueryRequest request, CancellationToken cancellationToken)
    {
        var response = await _employeeReadRepo.GetAll()
            .Select(employee => new GetAllEmployeeQueryResponse
            {
                Id = employee.Id,
                NameSurname = employee.NameSurname,
            }).ToListAsync();
        return response;
    }
}
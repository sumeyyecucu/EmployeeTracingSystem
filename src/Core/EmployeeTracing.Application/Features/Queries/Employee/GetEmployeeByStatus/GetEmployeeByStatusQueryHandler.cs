using EmployeeTracing.Application.Features.Queries.Employee.GetActiveEmployee;
using EmployeeTracing.Application.Repositories.EmployeeRepo;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EmployeeTracing.Application.Features.Employee.Queries;

public class GetEmployeeByStatusQueryHandler 
    : IRequestHandler<GetEmployeeByStatusQueryRequest, List<GetEmployeeByStatusQueryResponse>>
{
    private readonly IEmployeeReadRepo _employeeReadRepo;

    public GetEmployeeByStatusQueryHandler(IEmployeeReadRepo employeeReadRepo)
    {
        _employeeReadRepo = employeeReadRepo;
    }

    public async Task<List<GetEmployeeByStatusQueryResponse>> Handle(
        GetEmployeeByStatusQueryRequest request,
        CancellationToken cancellationToken)
    {
        
        var query = _employeeReadRepo.GetAll().AsNoTracking();

        var today = DateTime.UtcNow.Date; 

        switch ((request.Status ?? "all").ToLowerInvariant())
        {
            case "active":
                
                query = query.Where(e => !e.TerminationDate.HasValue 
                                         || e.TerminationDate.Value.Date >= today);
                break;
            
            case "passive": 
                query = query.Where(e => e.TerminationDate.HasValue 
                                         && e.TerminationDate.Value.Date < today);
                break;

            case "all":
            default:
                // filtre yok
                break;
        }

        return await query
            .Select(e => new GetEmployeeByStatusQueryResponse
            {
                Id = e.Id,
                NameSurname = e.NameSurname,
                Email = e.Email,
                Phone = e.Phone,
                DepartmentName = e.Department.DepartmentName,
                Address         = e.Address,
                Title           = e.Title,
              
            })
            .ToListAsync(cancellationToken);
    }
}

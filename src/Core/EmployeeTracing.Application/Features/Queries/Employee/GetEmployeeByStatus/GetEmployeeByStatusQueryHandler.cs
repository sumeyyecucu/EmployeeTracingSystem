using EmployeeTracing.Application.Features.Queries.Employee.GetActiveEmployee;
using EmployeeTracing.Application.Repositories.EmployeeRepo;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EmployeeTracing.Application.Features.Employee.Queries;

public class GetActiveEmployeeQueryHandler 
    : IRequestHandler<GetActiveEmployeeQueryRequest, List<GetActiveEmployeeQueryResponse>>
{
    private readonly IEmployeeReadRepo _employeeReadRepo;

    public GetActiveEmployeeQueryHandler(IEmployeeReadRepo employeeReadRepo)
    {
        _employeeReadRepo = employeeReadRepo;
    }

    public async Task<List<GetActiveEmployeeQueryResponse>> Handle(
        GetActiveEmployeeQueryRequest request,
        CancellationToken cancellationToken)
    {
        // IQueryable<EmployeeEntity> bekliyorum burada
        var query = _employeeReadRepo.GetAll().AsNoTracking();

        var today = DateTime.UtcNow.Date; // sadece gün bazlı karşılaştır

        switch ((request.Status ?? "all").ToLowerInvariant())
        {
            case "active":
                // Aktif: ayrılma tarihi yok ya da bugün/gelecek tarih
                query = query.Where(e => !e.TerminationDate.HasValue 
                                         || e.TerminationDate.Value.Date >= today);
                break;

            case "passive": // veya "inactive" demek istiyorsan UI ile aynı olmalı
                // Pasif: ayrılma tarihi var ve bugün'den küçük
                query = query.Where(e => e.TerminationDate.HasValue 
                                         && e.TerminationDate.Value.Date < today);
                break;

            case "all":
            default:
                // filtre yok
                break;
        }

        return await query
            .Select(e => new GetActiveEmployeeQueryResponse
            {
                NameSurname = e.NameSurname,
                Email = e.Email,
                Phone = e.Phone,
                DepartmentName = e.Department.DepartmentName,
                Address         = e.Address,
                Title           = e.Title,
                HireDate        = e.HireDate,
                TerminationDate = e.TerminationDate,
                IsStudent       = e.IsStudent,
                University      = e.University,
                Major           = e.Major,
                GraduationDate  = e.GraduationDate, 
            })
            .ToListAsync(cancellationToken);
    }
}

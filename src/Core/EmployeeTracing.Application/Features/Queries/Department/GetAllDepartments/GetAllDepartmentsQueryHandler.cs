using EmployeeTracing.Application.Repositories.DepartmentRepo;
using EmployeeTracing.Domain.Entities.LookupEntities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EmployeeTracing.Application.Features.Queries.Department.GetAllDepartments;

public class GetAllDepartmentsQueryHandler : IRequestHandler<GetAllDepartmentsQueryRequest, List<GetAllDepartmentsQueryResponse>>
{
    private readonly IDepartmentReadRepo  _departmentReadRepo;

    public GetAllDepartmentsQueryHandler(IDepartmentReadRepo departmentReadRepo)
    {
        _departmentReadRepo = departmentReadRepo;
    }

    public async Task<List<GetAllDepartmentsQueryResponse>> Handle(GetAllDepartmentsQueryRequest request, CancellationToken cancellationToken)
    {
        IQueryable<DepartmentEntity> departments=  _departmentReadRepo.GetAll();
        return await departments.Select(e => new GetAllDepartmentsQueryResponse()
        {
            DepartmentId=e.Id,
            DepartmentName = e.DepartmentName
        }).ToListAsync(cancellationToken);
       

    }
}
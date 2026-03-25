using EmployeeTracing.Application.Repositories.DepartmentRepo;
using EmployeeTracing.Application.Repositories.EmployeeRepo;
using EmployeeTracing.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EmployeeTracing.Application.Features.Queries.Employee.GetEmployeeByDepartment;

public class GetEmployeeByDepartmentQueryHandler : IRequestHandler<GetEmployeeByDepartmentQueryRequest, List<GetEmployeeByDepartmentQueryResponse>>
{
    private readonly IDepartmentReadRepo _departmentReadRepo;
    private readonly IEmployeeReadRepo _employeeReadRepo;

    public GetEmployeeByDepartmentQueryHandler(IDepartmentReadRepo departmentReadRepo, IEmployeeReadRepo employeeReadRepo)
    {
        _departmentReadRepo = departmentReadRepo;
        _employeeReadRepo = employeeReadRepo;
    }

    public async Task<List<GetEmployeeByDepartmentQueryResponse>> Handle(GetEmployeeByDepartmentQueryRequest request, CancellationToken cancellationToken)
    {
        var departments = await  _departmentReadRepo.GetAll().ToListAsync();
        List<GetEmployeeByDepartmentQueryResponse> filteredEmployees = new List<GetEmployeeByDepartmentQueryResponse>();
        foreach (var department in departments)
        {
            List<EmployeeEntity> employeeByDepartment;
            employeeByDepartment = await _employeeReadRepo.Table.Include(x=>x.Department)
                .Where(employee => employee.DepartmentId == department.Id).ToListAsync();
            var employee = new GetEmployeeByDepartmentQueryResponse()
            {
                DepartmentName = department.DepartmentName,
                Count = employeeByDepartment.Count
            };
            filteredEmployees.Add(employee);
        }
        return filteredEmployees;
    }
}
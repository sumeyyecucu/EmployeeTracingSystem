using MediatR;

namespace EmployeeTracing.Application.Features.Commands.Department.DeleteDepartment;

public class DeleteDepartmentCommandRequest :  IRequest
{
    public Guid DepartmentId { get; set; }
}
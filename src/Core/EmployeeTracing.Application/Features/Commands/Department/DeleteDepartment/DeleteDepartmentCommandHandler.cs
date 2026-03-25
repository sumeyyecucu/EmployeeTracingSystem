using EmployeeTracing.Application.Repositories.DepartmentRepo;
using MediatR;

namespace EmployeeTracing.Application.Features.Commands.Department.DeleteDepartment;

public class DeleteDepartmentCommandHandler : IRequestHandler<DeleteDepartmentCommandRequest>
{
    private readonly IDepartmentWriteRepo _departmentWriteRepo;

    public DeleteDepartmentCommandHandler(IDepartmentWriteRepo departmentWriteRepo)
    {
        _departmentWriteRepo = departmentWriteRepo;
    }

    public async Task Handle(DeleteDepartmentCommandRequest request, CancellationToken cancellationToken)
    {
        await _departmentWriteRepo.RemoveAsync(request.DepartmentId);
        await _departmentWriteRepo.SaveAsync();
    }
}
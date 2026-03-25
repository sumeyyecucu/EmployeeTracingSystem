using EmployeeTracing.Application.Repositories.EmployeeRepo;
using MediatR;

namespace EmployeeTracing.Application.Features.Commands.Employee.DeleteEmployee;

public class DeleteEmployeeCommandHandler :  IRequestHandler<DeleteEmployeeCommandRequest, bool>
{
    private readonly IEmployeeWriteRepo _employeeWriteRepo;
    private readonly IEmployeeReadRepo _employeeReadRepo;

    public DeleteEmployeeCommandHandler(IEmployeeWriteRepo employeeWriteRepo, IEmployeeReadRepo employeeReadRepo)
    {
        _employeeWriteRepo = employeeWriteRepo;
        _employeeReadRepo = employeeReadRepo;
    }

    public async Task<bool> Handle(DeleteEmployeeCommandRequest request, CancellationToken cancellationToken)
    {
        var entity = await _employeeReadRepo.GetByIdAsync(request.Id);
        if (entity is null) return false;

        // 2) Sil
        await _employeeWriteRepo.RemoveAsync(request.Id); // RemoveAsync yerine sync remove + SaveAsync de olur
        var affected = await _employeeWriteRepo.SaveAsync();

        return affected > 0; // etkilenen satır sayısı > 0 olmalı
        
    }
}
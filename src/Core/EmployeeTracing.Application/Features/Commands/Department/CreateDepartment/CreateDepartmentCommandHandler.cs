using EmployeeTracing.Application.Repositories.DepartmentRepo;
using EmployeeTracing.Domain.Entities.LookupEntities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EmployeeTracing.Application.Features.Commands.Department.CreateDepartment;

public class CreateDepartmentCommandHandler : IRequestHandler<CreateDepartmentCommandRequest,CreateDepartmentCommandResponse>
{
    private readonly IDepartmentReadRepo _departmentReadRepo;
    private readonly IDepartmentWriteRepo _departmentWriteRepo;

    public CreateDepartmentCommandHandler(IDepartmentReadRepo departmentReadRepo, IDepartmentWriteRepo departmentWriteRepo)
    {
        _departmentReadRepo = departmentReadRepo;
        _departmentWriteRepo = departmentWriteRepo;
    }

    public async Task<CreateDepartmentCommandResponse> Handle(CreateDepartmentCommandRequest request, CancellationToken cancellationToken)
    {
       var  input = request.Name.Trim();
       if (string.IsNullOrWhiteSpace(input))
           throw new ArgumentException("Name is required.", nameof(request.Name));
       var normalized = input.ToLowerInvariant();
       var exists = await  _departmentReadRepo.GetAll().AsTracking().AnyAsync(e=>e.NormalizedName==normalized,cancellationToken);
       if (exists)
           throw new InvalidOperationException("Inventory type with the same name already exists.");
       var entity = DepartmentEntity.Create(Guid.NewGuid(), request.Name);
       await _departmentWriteRepo.AddAsync(entity);
       await _departmentWriteRepo.SaveAsync();
       return new CreateDepartmentCommandResponse()
       {
           Id = entity.Id,
           Name = entity.DepartmentName
       };
    }
}
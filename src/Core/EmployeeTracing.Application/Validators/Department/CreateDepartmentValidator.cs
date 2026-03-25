using EmployeeTracing.Domain.Entities.LookupEntities;
using FluentValidation;

namespace EmployeeTracing.Application.Validators.Department;

public class CreateDepartmentValidator : AbstractValidator<DepartmentEntity>
{
    public CreateDepartmentValidator()
    {
        RuleFor(x => x.DepartmentName)
            .NotNull()
            .NotEmpty()
            .WithMessage("Department name cannot be empty")
            .MaximumLength(150)
            .MinimumLength(5)
            .WithMessage("Department name must be less than 150 and more than 5 characters ");
    }
    
}
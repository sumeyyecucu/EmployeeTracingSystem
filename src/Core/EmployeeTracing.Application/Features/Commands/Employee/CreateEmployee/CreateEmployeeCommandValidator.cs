using FluentValidation;

namespace EmployeeTracing.Application.Features.Commands.Employee.CreateEmployee;

public class CreateEmployeeCommandValidator : AbstractValidator<CreateEmployeeCommandRequest>
{
    public CreateEmployeeCommandValidator()
    {
        RuleFor( x => x.NameSurname )
            .NotEmpty().WithMessage("Name field is required")
            .MaximumLength(50).WithMessage("Name field is too long")
            .MinimumLength(5).WithMessage("Name field is too short");
        
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email field is required")
            .EmailAddress().WithMessage("Invalid email address");

        RuleFor(x => x.Phone)
            .NotEmpty().WithMessage("Phone field is required")
            .Must(phone => !string.IsNullOrWhiteSpace(phone) && phone.Replace(" ", "").Length == 11)
            .WithMessage("Phone number must be 11 digits")
            .Must(phone => phone.Replace(" ", "").StartsWith("05"))
            .WithMessage("Phone number must start with 05");
            
       
        RuleFor(x => x.GraduationDate)
            .NotEmpty().WithMessage("Mezuniyet tarihi zorunludur.")
            .When(x => x.IsStudent == false);
        
        RuleFor(x => x.TerminationDate)
            .NotEmpty().WithMessage("İşten ayrılma tarihi zorunludur.")
            .When(x => x.IsStillWorking == false);



    }
   
    
}
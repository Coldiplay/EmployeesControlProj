using Employees_Control_API.Model.DTO;
using FluentValidation;

namespace Employees_Control_API.Tools.Validators;

public class EmployeeDTOValidator : AbstractValidator<EmployeeDTO>
{
    public EmployeeDTOValidator()
    {
        RuleFor(e => e.FirstName).NotEmpty().WithMessage("First Name is required");
        RuleFor(e => e.LastName).NotEmpty().WithMessage("Last Name is required");
        RuleFor(e => e.Position).NotEmpty().WithMessage("Email is required");
        RuleFor(e => e.HireDate)
            .NotEmpty()
            .GreaterThanOrEqualTo(new DateTime(1900, 1, 1))
            .WithMessage("Invalid Hire date");
        
    }
}
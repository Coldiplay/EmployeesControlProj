using Employees_Control_API.Model.DTO;
using FluentValidation;

namespace Employees_Control_API.Tools.Validators;

public class CreateEmployeeDtoValidator : AbstractValidator<CreateEmployeeDTO>
{
    public CreateEmployeeDtoValidator()
    {
        RuleFor(e => (EmployeeDTO)e).SetValidator(new EmployeeDTOValidator());
        RuleFor(employee => employee.Username).NotNull().NotEmpty();
        RuleFor(employee => employee.Password).NotNull().NotEmpty().Length(8, 16);
    }
    
}
using Employees_Control_API.Model.DTO;
using FluentValidation;

namespace Employees_Control_API.Tools.Validators;

public class ShiftDTOValidator : AbstractValidator<ShiftDTO>
{
    public ShiftDTOValidator()
    {
        RuleFor(s => s.EndDateTime).GreaterThan(s => s.StartDateTime);
        //RuleFor(s => s.)
    }
}
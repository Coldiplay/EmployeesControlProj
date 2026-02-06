using Employees_Control_API.Db;

namespace Employees_Control_API.Model.DTO;

public class ShiftDTO
{
    public int Id { get; set; }

    public int EmployeeId { get; set; }

    public DateTime StartDateTime { get; set; }

    public DateTime EndDateTime { get; set; }

    public string? Description { get; set; }

    public EmployeeDTO? Employee { get; set; } = null!;

    public static explicit operator Shift(ShiftDTO dto)
    {
        var shift = new Shift()
        {
            Id = dto.Id,
            EmployeeId = dto.EmployeeId,
            StartDateTime = dto.StartDateTime,
            EndDateTime = dto.EndDateTime,
            Description = dto.Description
        };
        if (dto.Employee is not null)
            shift.Employee = (Employee)dto.Employee;
        return shift;
    }

    public static explicit operator ShiftDTO(Shift model) => new()
    {
        Id = model.Id,
        EmployeeId = model.EmployeeId,
        StartDateTime = model.StartDateTime,
        EndDateTime = model.EndDateTime,
        Description = model.Description,
        Employee = (EmployeeDTO)model.Employee
    };
}
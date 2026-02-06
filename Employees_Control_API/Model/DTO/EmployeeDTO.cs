using Employees_Control_API.Db;

namespace Employees_Control_API.Model.DTO;

public class EmployeeDTO
{
    public int Id { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string Position { get; set; } = null!;

    public DateTime HireDate { get; set; }

    public bool? IsActive { get; set; }

    public static explicit operator EmployeeDTO(Employee model) => new EmployeeDTO()
        {
            Id =  model.Id,
            FirstName = model.FirstName,
            LastName = model.LastName,
            Position = model.Position,
            HireDate = model.HireDate,
            IsActive = model.IsActive,
        };

    public static explicit operator Employee(EmployeeDTO dto) => new Employee()
    {
        Id = dto.Id,
        FirstName = dto.FirstName,
        LastName = dto.LastName,
        Position = dto.Position,
        HireDate = dto.HireDate,
        IsActive = dto.IsActive
    };
}
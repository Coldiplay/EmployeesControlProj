using Employees_Control_App.Models.DTO;

namespace Employees_Control_API.Model.DTO;

public class CreateEmployeeDTO : EmployeeDTO
{
    public string Username { get; set; } = null!;
    public string Password { get; set; } = null!;
    public int RoleId { get; set; }
    
}
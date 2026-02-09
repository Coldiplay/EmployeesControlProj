using Employees_Control_API.Model.DTO;
using Employees_Control_App.Models.DTO;

namespace Employees_Control_API.Model;

public class AuthInfo
{
    public EmployeeDTO Employee { get; set; }
    public RoleDTO Role { get; set; }
}
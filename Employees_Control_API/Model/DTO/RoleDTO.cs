using Employees_Control_API.Db;

namespace Employees_Control_API.Model.DTO;

public class RoleDTO
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;


    public static explicit operator RoleDTO(Role role) => new RoleDTO()
    {
        Id = role.Id,
        Title = role.Title
    };

    public static explicit operator Role(RoleDTO role) => new Role()
    {
        Id = role.Id,
        Title = role.Title
    };
}
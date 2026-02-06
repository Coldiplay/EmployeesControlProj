using System.Security.Cryptography;
using System.Text;
using Employees_Control_API.Db;
using Employees_Control_API.Model.DTO;
using Employees_Control_API.Tools.MiddleWares;
using Employees_Control_API.Tools.Validators;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Employees_Control_API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly Nve020226EmployeesControlContext _context;

        public EmployeesController(Nve020226EmployeesControlContext context)
        {
            _context = context;
        }

        // GET: api/Employees
        [HttpGet]
        public async Task<ActionResult<IEnumerable<EmployeeDTO>>> GetEmployees()
        {
            return (await _context.Employees.ToListAsync())
                .Select(e => (EmployeeDTO)e).ToList();
        }

        // GET: api/Employees/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<EmployeeDTO>> GetEmployee(int id)
        {
            var employee = await _context.Employees.FindAsync(id);

            if (employee == null)
            {
                return NotFound();
            }

            return (EmployeeDTO)employee;
        }

        // PUT: api/Employees/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id:int}")]
        public async Task<IActionResult> PutEmployee(int id, EmployeeDTO employee)
        {
            await CheckEmployee(employee);
            
            
            if (id != employee.Id)
            {
                return BadRequest();
            }

            if (!EmployeeExists(employee.Id) ||
                (await _context.Employees.FindAsync(employee.Id)) is not { } employe) 
                return NoContent();
            
            
            employe.FirstName = employee.FirstName;
            employe.LastName = employee.LastName;
            employe.HireDate = employee.HireDate;
            employe.Position = employee.Position;
            employe.IsActive = employee.IsActive;
            _context.Entry(employee).State = EntityState.Modified;
                
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EmployeeExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }


            return Ok();
        }

        // POST: api/Employees
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult> PostEmployee(CreateEmployeeDTO employee)
        {
            await CheckCreateEmployee(employee);
            
            if (await _context.Credentials.AnyAsync(c => c.Username.Equals(employee.Username)))
                return BadRequest();


            var passHash = BCrypt.Net.BCrypt.HashPassword(employee.Password);
            var credential = new Credential()
            {
                EmployeeId = employee.Id,
                RoleId = employee.RoleId,
                Username = employee.Username,
                PasswordHash = passHash 
            };
            _context.Credentials.Add(credential);
            _context.Employees.Add((Employee)employee);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetEmployee", new { id = employee.Id }, employee);
        }

        // DELETE: api/Employees/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null)
            {
                return NotFound();
            }

            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool EmployeeExists(int id)
        {
            return _context.Employees.Any(e => e.Id == id);
        }

        private async Task CheckEmployee(EmployeeDTO employeeDto)
        {
            var validator = new EmployeeDTOValidator();
            var result = await validator.ValidateAsync(employeeDto);
            if (!result.IsValid)
            {
                throw new ValidationException(result.Errors);
            }
        }

        private async Task CheckCreateEmployee(CreateEmployeeDTO employeeDto)
        {
            var validator = new CreateEmployeeDtoValidator();
            var result = await validator.ValidateAsync(employeeDto);
            if (!result.IsValid)
            {
                throw new ValidationException(result.Errors);
            }
        }
    }
}

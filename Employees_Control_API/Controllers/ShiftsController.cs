using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Employees_Control_API.Db;
using Employees_Control_API.Model.DTO;
using Employees_Control_API.Tools.Validators;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Employees_Control_API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ShiftsController : ControllerBase
    {
        private readonly Nve020226EmployeesControlContext _context;

        public ShiftsController(Nve020226EmployeesControlContext context)
        {
            _context = context;
        }

        // GET: api/Shifts
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ShiftDTO>>> GetShifts()
        {
            return (await _context.Shifts
                .Include(s => s.Employee)
                .ToListAsync())
                .Select(s => (ShiftDTO)s)
                .ToList();
        }

        // GET: api/Shifts/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<ShiftDTO>> GetShift(int id)
        {
            var shift = await _context.Shifts.Include(s => s.Employee)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (shift == null)
            {
                return NotFound();
            }

            return (ShiftDTO)shift;
        }

        // PUT: api/Shifts/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id:int}")]
        public async Task<IActionResult> PutShift(int id, ShiftDTO shiftDto)
        {
            await ValidateShift(shiftDto);
            
            if (id != shiftDto.Id)
            {
                return BadRequest();
            }
            
            var shift = await _context.Shifts.FindAsync(shiftDto.Id);
            if (shift is null) return NotFound();
            
            _context.Entry(shiftDto).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ShiftExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/Shifts
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<ShiftDTO>> PostShift(ShiftDTO shift)
        {
            await ValidateShift(shift);
            // if (shift.EndDateTime > shift.StartDateTime ||
            //     !await _context.Employees.AnyAsync(e => e.Id == shift.EmployeeId))
            //     return BadRequest();
            
            _context.Shifts.Add((Shift)shift);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetShift", new { id = shift.Id }, shift);
        }

        // DELETE: api/Shifts/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteShift(int id)
        {
            var shift = await _context.Shifts.FindAsync(id);
            if (shift == null)
            {
                return NotFound();
            }

            _context.Shifts.Remove(shift);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpGet("employee/{employeeId:int}")]
        public async Task<ActionResult<IEnumerable<ShiftDTO>>> GetLast30Shifts(int employeeId)
        {
            if (!await _context.Employees.AnyAsync(e => e.Id == employeeId))
                BadRequest();

            var list = (await _context.Shifts.Where(s => s.EmployeeId == employeeId).ToListAsync())
                .Select(shift => (ShiftDTO)shift).ToList();
            return list;
        }

        private bool ShiftExists(int id)
        {
            return _context.Shifts.Any(e => e.Id == id);
        }

        private async Task ValidateShift(ShiftDTO shift)
        {
            var validator = new ShiftDTOValidator();
            var result = await validator.ValidateAsync(shift);
            if (!result.IsValid)
            {
                throw new ValidationException(result.Errors);
            }
        }
    }
}

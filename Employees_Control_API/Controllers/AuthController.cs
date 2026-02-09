using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Employees_Control_API.Config;
using Employees_Control_API.Db;
using Employees_Control_API.Model;
using Employees_Control_API.Model.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace Employees_Control_API.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly Nve020226EmployeesControlContext _db;
        public AuthController(Nve020226EmployeesControlContext db)
        {
            _db = db;
        }
        
        [HttpPost]
        public async Task<ActionResult> Login(string username, string password)
        {
            var passwordHash = BCrypt.Net.BCrypt.HashPassword(password);
            
            var user = await _db.Credentials.FirstOrDefaultAsync(s=>
                s.Username == username && 
                s.PasswordHash == passwordHash);
            if (user == null)
                return Unauthorized();
        
            var claims = new List<Claim> {
                //Кладём Id (если нужно)
                new Claim(ClaimValueTypes.Integer32, user.Id.ToString())
            };
            var jwt = new JwtSecurityToken(
                issuer: AuthConfig.ISSUER,
                //кладём полезную нагрузку
                claims: claims,
                //устанавливаем время жизни токена 2 минуты
                expires: DateTime.UtcNow.AddMinutes(AuthConfig.LIFETIME),
                signingCredentials: new SigningCredentials(
                    AuthConfig.GetKey(), 
                    SecurityAlgorithms.HmacSha256));
                    
            string token = new JwtSecurityTokenHandler().WriteToken(jwt);

            return new OkObjectResult(token);
        }

        [Authorize]
        [HttpGet]
        public async Task<ActionResult> Profile()
        {
            var claim = HttpContext.User.Claims.FirstOrDefault(c => c.Type.Equals(ClaimValueTypes.Integer32));
            if (claim is null)
                return Unauthorized();
            
            var credential = await _db.Credentials
                .Include(e => e.Employee)
                .Include(e => e.Role)
                .FirstOrDefaultAsync(s => 
                    s.Id == Convert.ToInt32(claim.Value));
            
            if (credential is null)
                return Unauthorized();
            
            

            
            return new OkObjectResult(new AuthInfo()
            {
                Employee = (EmployeeDTO)credential.Employee,
                Role = (RoleDTO)credential.Role,
            });
        }
    }
}

// using System.IdentityModel.Tokens.Jwt;
// using System.Security.Claims;
// using System.Security.Cryptography;
// using System.Text;
// using Employees_Control_API.Config;
// using Employees_Control_API.Db;
// using MediatR;
// using Microsoft.AspNetCore.Mvc;
// using Microsoft.EntityFrameworkCore;
// using Microsoft.IdentityModel.Tokens;
//
// namespace Employees_Control_API.CQRS.Authentification.Read;
//
// public class LoginCommand : IRequest<ActionResult>
// {
//     public string Username { get; set; }
//     public string Password { get; set; }
//     
//     public class LoginCommandHandler : IRequestHandler<LoginCommand, ActionResult>
//     {
//         private readonly Nve020226EmployeesControlContext _context;
//
//         public LoginCommandHandler(Nve020226EmployeesControlContext context)
//         {
//             _context = context;
//         }
//         
//         public async Task<ActionResult> Handle(LoginCommand request, CancellationToken ct)
//         {
//             var passwordHash = Encoding.UTF8.GetString(
//                 SHA256.HashData(Encoding.UTF8.GetBytes(request.Password)));
//             
//             var user = await _context.Credentials.FirstOrDefaultAsync(s=>
//                 s.Username == request.Username && 
//                 s.PasswordHash == passwordHash, cancellationToken: ct);
//             if (user == null)
//                 return Unauthorized();
//         
//             var claims = new List<Claim> {
//                 //Кладём Id (если нужно)
//                 new Claim(ClaimValueTypes.Integer32, user.Id.ToString())
//             };
//             var jwt = new JwtSecurityToken(
//                 issuer: AuthConfig.ISSUER,
//                 //кладём полезную нагрузку
//                 claims: claims,
//                 //устанавливаем время жизни токена 2 минуты
//                 expires: DateTime.UtcNow.AddMinutes(AuthConfig.LIFETIME),
//                 signingCredentials: new SigningCredentials(
//                     AuthConfig.GetKey(), 
//                     SecurityAlgorithms.HmacSha256));
//                     
//             string token = new JwtSecurityTokenHandler().WriteToken(jwt);
//
//             return new OkObjectResult(token);
//         }
//     }
// }
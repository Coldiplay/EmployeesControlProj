using System.Reflection;
using Employees_Control_API.Config;
using Employees_Control_API.Db;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace Employees_Control_API;

public class Program
{
    public static void Main(string[] args)
    {
        //var test = Environment.GetEnvironmentVariables();
        
        
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.

        // builder.Services.AddMediatR(cfg =>
        // {
        //     cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
        // });
        builder.Services.AddSwaggerGen();
        
        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters()
                {
                    ValidateIssuer = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = AuthConfig.ISSUER,
                    IssuerSigningKey = AuthConfig.GetKey()
                };
            });
        
        builder.Services.AddDbContext<Nve020226EmployeesControlContext>();
        

        builder.Services.AddControllers();
        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi();

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.MapSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();

        app.UseAuthentication();
        app.UseAuthorization();


        app.MapControllers();

        app.Run();
    }
}
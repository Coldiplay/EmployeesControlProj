using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Employees_Control_API.Model;
using Microsoft.Extensions.DependencyInjection;

namespace Employees_Control_App.Services;

public class AuthService : IAuthService
{
    public async Task<string> GetTokenAsync(string username, string password)
    {
        var client = Helper.Services.GetRequiredService<HttpClient>();

        var response = await client.PostAsJsonAsync("Auth/Login", new { username, password });

        var result =  await response.Content.ReadFromJsonAsync<>();
        
        
        return "";
    }

    public Task SaveTokenAsync(string token)
    {
        throw new System.NotImplementedException();
    }

    public Task ClearTokenAsync()
    {
        throw new System.NotImplementedException();
    }
}
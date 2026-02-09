using System.Threading.Tasks;

namespace Employees_Control_App.Services;

public interface IAuthService
{
    Task<string> GetTokenAsync(string username, string password);
    Task SaveTokenAsync(string token);
    Task ClearTokenAsync();
}
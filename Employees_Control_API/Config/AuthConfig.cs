using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace Employees_Control_API.Config;

public static class AuthConfig
{
    public const string ISSUER = "server";
    public const int LIFETIME = 3;
    private const string KEY = "fdljzgkjvskaebvaugfbaekbraweng";
    public static SymmetricSecurityKey GetKey() => 
        new SymmetricSecurityKey(Encoding.UTF8.GetBytes(KEY));
}
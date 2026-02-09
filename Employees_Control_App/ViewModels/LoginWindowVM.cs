using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Employees_Control_App.ViewModels;

public partial class LoginWindowVM : ViewModelBase
{
    
    public string Username { get; set; } = "";
    public string Password { get; set; } = "";


    [RelayCommand]
    public async Task LoginCommand()
    {
        
    }
    
    
}
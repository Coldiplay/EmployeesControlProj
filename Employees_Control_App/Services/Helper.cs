using Employees_Control_App.ViewModels;
using Employees_Control_App.Views;
using Microsoft.Extensions.DependencyInjection;

namespace Employees_Control_App.Services;

public static class Helper
{
    public static ServiceProvider Services { get; private set; }
    public static void Load()
    {
        var services = new ServiceCollection();
        services.AddTransient<MainWindow>(s => new MainWindow()
        {
            DataContext = new MainWindowViewModel()
        });
        services.AddSingleton<LoginWindow>(s => new LoginWindow() {DataContext = new LoginWindowVM()});
    }

    // public static T GetService<T>()
    // {
    //     return Services.GetService<T>();
    // }

}
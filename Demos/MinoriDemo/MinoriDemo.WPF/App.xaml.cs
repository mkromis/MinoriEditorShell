using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MinoriDemo.Core.ViewModels;
using MinoriEditorShell.Platforms.Wpf.Hosting;
using MvvmCross.Platforms.Wpf.Hosting;
using MvvmCross.Platforms.Wpf.Views;
using MvvmCross.Plugin.Messenger;

namespace MinoriDemo.WpfCore;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : MvxApplication
{
    override protected void OnStartup(System.Windows.StartupEventArgs e)
    {
        base.OnStartup(e);
        MainWindow mainWindow = new();
        MesWpfHostBuilder.CreateBuilder(mainWindow)
            .StartWith<MainViewModel>(o => o.AddViewAssembly(typeof(App).Assembly))
            .ConfigureServices(services => services
                // Add logging
                .AddLogging(log => log
                    .SetMinimumLevel(0)
                    .AddDebug()
                    )
                // Add MvvmCross plugins
                .AddMvxBindings()
                .AddMvxMessenger()
            )
            .Build()
            .Start()
            .GetAwaiter().GetResult();
        mainWindow.Show();
    }
}
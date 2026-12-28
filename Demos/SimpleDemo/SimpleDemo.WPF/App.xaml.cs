using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MinoriEditorShell.Platforms.Wpf.Hosting;
using MvvmCross.Platforms.Wpf.Hosting;
using MvvmCross.Platforms.Wpf.Views;
using MvvmCross.Plugin.Messenger;
using SimpleDemo.Core.Services;
using SimpleDemo.Core.ViewModels;
using System.Windows;

namespace SimpleDemo.Wpf
{
    public partial class App : MvxApplication
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            MainWindow mainWindow = new();
            MesWpfHostBuilder.CreateBuilder(mainWindow)
                .StartWith<MainViewModel>(o => o.AddViewAssembly(typeof(App).Assembly))
                .ConfigureServices(services => services
                    .AddTransient<ICalculationService, CalculationService>()
                    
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
}
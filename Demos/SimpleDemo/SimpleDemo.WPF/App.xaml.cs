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
            // MesWpfHostBuilder is a helper class that sets up the necessary services
            // and presenters for the dockable documents to work correctly.
            MesWpfHostBuilder.CreateBuilder(mainWindow)
                // The Options added to the StartWith method does not seem to have a real effect.
                // That may change in a future update. See also MvvmCross's migration document.
                .StartWith<MainViewModel>(o => o.AddViewAssembly(typeof(App).Assembly))
                .ConfigureServices(services => services
                    // Add any services from the core project so that they will
                    // be available for dependency injection in the WPF project.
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

            // If you are seeing a duplicate window, it is likely because you have a
            // MainWindow.xaml file set as a 'StartupUri' in the xaml file. 
            mainWindow.Show();
        }
    }
}
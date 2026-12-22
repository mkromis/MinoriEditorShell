using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MvvmCross.Core;
using MvvmCross.DependencyInjection;
using MvvmCross.Navigation;
using MvvmCross.Platforms.Wpf.Hosting;
using MvvmCross.Platforms.Wpf.Views;
using MvvmCross.Plugin.Messenger;
using MvvmCross.Plugin.ResxLocalization;
using SimpleDemo.Core.Services;
using SimpleDemo.Core.ViewModels;
using SimpleDemo.Wpf.Views;
using System.Windows;

namespace SimpleDemo.Wpf
{
    public partial class App : MvxApplication
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            MainWindow mainWindow = new();
            MvxWpfHostBuilder.CreateBuilder(mainWindow)
                .UseNavigationService<MvxNavigationService>()
                .StartWith<MainViewModel>(o => o.AddViewAssembly(typeof(App).Assembly))
                .ConfigureServices(services => services
                    .AddTransient<ICalculationService, CalculationService>()
                    .AddLogging(log => log
                        .SetMinimumLevel(0)
                        .AddDebug()
                        )
                    .AddMvxViewModels(typeof(MainViewModel).Assembly)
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
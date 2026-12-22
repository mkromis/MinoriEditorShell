using MvvmCross.Core;
using MvvmCross.Platforms.Wpf.Hosting;
using MvvmCross.Platforms.Wpf.Views;
using MvvmCross.Plugin.Messenger;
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
            var mainWindow = new MainWindow();
            MvxWpfHostBuilder.CreateBuilder(mainWindow)
                .StartWith<MainViewModel>(o =>
                {
                    o.AddViewAssembly(typeof(App).Assembly);
                })
                .ConfigureServices(services =>
                {
                    services.AddMvxBindings();
                    services.AddMvxMessenger();
                })
                .Build()
                .Start()
                .GetAwaiter().GetResult();
            mainWindow.Show();
        }

        //protected override void RegisterSetup()
        //{
        //    this.RegisterSetupType<Setup>();
        //}
    }
}
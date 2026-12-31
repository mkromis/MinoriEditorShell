using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MinoriDemo.Core.Modules.VirtualCanvas.Models;
using MinoriDemo.Core.ViewModels;
using MinoriDemo.RibbonWPF.Modules.VirtualCanvas.Models;
using MinoriEditorShell.Platforms.Wpf.Hosting;
using MvvmCross.Platforms.Wpf.Hosting;
using MvvmCross.Platforms.Wpf.Views;
using MvvmCross.Plugin.Messenger;

namespace MinoriDemo.RibbonWPF;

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
                .AddTransient<ITestShape, TestShape>()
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


#warning fix setup

//    protected override void InitializeLastChance(IMvxIoCProvider iocProvider)
//    {
//        base.InitializeLastChance(iocProvider);

//        IMesThemeManager manager = Mvx.IoCProvider.Resolve<IMesThemeManager>();
//        foreach (IMesTheme theme in manager.Themes)
//        {
//            theme.Add(new Uri("pack://application:,,,/ColorPickerLib;component/Themes/Generic.xaml"));
//        }
//    }
//}
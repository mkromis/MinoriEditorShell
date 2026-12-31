using Microsoft.Extensions.DependencyInjection;
using MinoriEditorShell.Modules.Services;
using MinoriEditorShell.Platforms.Wpf.Presenters;
using MinoriEditorShell.Platforms.Wpf.Services;
using MinoriEditorShell.Services;
using MinoriEditorShell.ViewModels;
using MvvmCross.Base;
using MvvmCross.Hosting;
using MvvmCross.Platforms.Wpf.Presenters;
using MvvmCross.Platforms.Wpf.Views;
using MvvmCross.ViewModels;
using MvvmCross.Views;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace MinoriEditorShell.Platforms.Wpf.Hosting;
public class MesWpfHostBuilder : MvxHostBuilder
{
    public static MesWpfHostBuilder CreateBuilder(Window mainWindow)
    {
        ArgumentNullException.ThrowIfNull(mainWindow);
        MesWpfHostBuilder builder = new();
        builder.Initialize(mainWindow);
        return builder;
    }

    private void Initialize(Window mainWindow)
    {
        UsePresenter<MesWpfViewPresenter>();
        UseViewDispatcher<MvxWpfViewDispatcher>();

        // Mes checks
        if (mainWindow is IMesWindow mesWindow)
        {
            Services.AddSingleton<IMesWindow>(_ => mesWindow);
        }

        // Try setup needed services.
        Services.AddSingleton(_ => mainWindow);
        Services.AddSingleton<Dispatcher>(_ => mainWindow.Dispatcher);

        // This should be the main content control of the main window, where views will be displayed.
        Services.AddSingleton<ContentControl>(_ => (ContentControl)mainWindow);
        Services.AddSingleton<IMvxWpfViewPresenter, MesWpfViewPresenter>();

        // Aliases
        Services.AddSingleton<IMvxMainThreadAsyncDispatcher>(sp => sp.GetRequiredService<IMvxViewDispatcher>());
        Services.AddSingleton<IMvxMainThreadDispatcher>(sp => sp.GetRequiredService<IMvxViewDispatcher>());

        // Views container — populated lazily from all IMvxMacViewRegistration entries
        Services.AddSingleton<IMvxWpfViewLoader>(sp => sp.GetRequiredService<IMvxWpfViewsContainer>());
        Services.AddSingleton<IMvxViewsContainer>(sp => sp.GetRequiredService<IMvxWpfViewsContainer>());

        // Custom MES services
        Services.AddSingleton<IMesDocumentManager, MesDocumentManagerViewModel>();
        Services.AddSingleton<IMesLayoutItemStatePersister, MesLayoutItemStatePersister>();
        Services.AddSingleton<IMesStatusBar, MesStatusBarViewModel>();
        Services.AddSingleton<IMesSettingsManager, MesSettingsManagerViewModel>();
        Services.AddSingleton<IMesThemeManager, MesThemeManager>();

        // Here we need to register the Views and ViewModels, but has to be done after the ServiceProvider is built.
        // This is a lazy registration, where we will scan all assemblies for Views and ViewModels and register them in the container.
        // My current reading of this is that the StartWith method should be connecting thru the MvxOptions to the MvxWpfViewPresenter, which will then use the IMvxWpfViewsContainer to resolve the views and viewmodels. But is not working
        Services.AddSingleton<IMvxWpfViewsContainer>(sp =>
        {
            MvxWpfViewsContainer container = new();

            Type[] allTypes = [.. AppDomain.CurrentDomain.GetAssemblies().SelectMany(assembly => assembly.GetTypes())];
            Type[] viewmodels = [.. allTypes.Where(x => x.IsSubclassOf(typeof(MvxViewModel)))];
            Type[] views = [.. allTypes.Where(x => x.IsSubclassOf(typeof(MvxWpfView)) || x.IsSubclassOf(typeof(Window)) /*&& !x.IsSubclassOf(typeof(IMvxWindow))*/)];

            foreach (Type viewModel in viewmodels)
            {
                Type view = views.FirstOrDefault(v => v.Name == viewModel.Name.Replace("ViewModel", "View"));
                if (view != null)
                {
                    container.Add(viewModel, view);
                }
            }

            return container;
        });

    }
}

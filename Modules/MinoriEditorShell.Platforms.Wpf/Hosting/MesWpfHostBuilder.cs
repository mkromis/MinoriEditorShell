using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using MinoriEditorShell.Platforms.Wpf.Presenters;
using MvvmCross.Base;
using MvvmCross.DependencyInjection;
using MvvmCross.Hosting;
using MvvmCross.Platforms.Wpf.Hosting;
using MvvmCross.Platforms.Wpf.Presenters;
using MvvmCross.Platforms.Wpf.Views;
using MvvmCross.ViewModels;
using MvvmCross.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace MinoriEditorShell.Platforms.Wpf.Hosting;
public class MesWpfHostBuilder : MvxHostBuilder
{
    public static MesWpfHostBuilder CreateBuilder(Window mainWindow)
    {
        ArgumentNullException.ThrowIfNull(mainWindow);
        var builder = new MesWpfHostBuilder();
        builder.Initialize(mainWindow);
        return builder;
    }

    private void Initialize(Window mainWindow)
    {
        // Try setup needed services.
        Services.AddSingleton(mainWindow);
        Services.AddSingleton<Dispatcher>(_ => mainWindow.Dispatcher);

        // This should be the main content control of the main window, where views will be displayed.
        Services.AddSingleton<ContentControl>(_ => (ContentControl)mainWindow);
        Services.AddSingleton<IMvxWpfViewPresenter, MvxWpfViewPresenter>();

        UsePresenter<MesWpfPresenter>();
        UseViewDispatcher<MvxWpfViewDispatcher>();

        // Aliases
        Services.AddSingleton<IMvxMainThreadAsyncDispatcher>(sp => sp.GetRequiredService<IMvxViewDispatcher>());
        Services.AddSingleton<IMvxMainThreadDispatcher>(sp => sp.GetRequiredService<IMvxViewDispatcher>());

        // Views container — populated lazily from all IMvxMacViewRegistration entries
        Services.AddSingleton<IMvxWpfViewLoader>(sp => sp.GetRequiredService<IMvxWpfViewsContainer>());
        Services.AddSingleton<IMvxViewsContainer>(sp => sp.GetRequiredService<IMvxWpfViewsContainer>());
        Services.AddSingleton<IMvxWpfViewsContainer>(sp =>
        {
            MvxWpfViewsContainer container = new();

            Type[] allTypes = [.. AppDomain.CurrentDomain.GetAssemblies().SelectMany(assembly => assembly.GetTypes())];
            Type[] viewmodels = [.. allTypes.Where(x => x.IsSubclassOf(typeof(MvxViewModel)))];
            Type[] views = [.. allTypes.Where(x => x.IsSubclassOf(typeof(MvxWpfView)))];

            foreach (Type viewModel in viewmodels)
            {
                Type? view = views.FirstOrDefault(v => v.Name == viewModel.Name.Replace("ViewModel", "View"));
                if (view != null)
                {
                    container.Add(viewModel, view);
                }
            }

            return container;
        });

    }
}

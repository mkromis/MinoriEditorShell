using MahApps.Metro.Controls;
using Microsoft.Extensions.DependencyInjection;
using MinoriEditorShell.Services;
using MvvmCross.Binding.BindingContext;
using MvvmCross.Hosting;
using MvvmCross.Platforms.Wpf.Views;
using MvvmCross.ViewModels;
using System;
using System.Linq;
using System.Windows;

namespace MinoriEditorShell.Platforms.Wpf.Views;

public class MesWindow : MetroWindow, IMesWindow, IMvxWindow, IMvxWpfView
{
    public IMvxViewModel ViewModel
    {
        get;
        set
        {
            field = value;
            DataContext = value;
            BindingContext.DataContext = value;
        }
    }

    public string Identifier { get; set; }

    public IMvxBindingContext BindingContext
    {
        get
        {
            if (field != null)
            {
                return field;
            }

#warning fix binding context
            //if (Mvx.IoCProvider != null)
            //{
            //    this.CreateBindingContext();
            //}

            return field;
        }
        set;
    }

    public string DisplayName
    {
        get => Title;
        set => Title = value;
    }

    public MesWindow()
    {
        Unloaded += MesWindow_Unloaded;
        Loaded += MesWindow_Loaded;
        Initialized += MesWindow_Initialized;
    }

    private void MesWindow_Initialized(object sender, EventArgs e)
    {
        if (this == Application.Current.MainWindow)
        {
#warning fix setup
            // Application startup
            // (Application.Current as MvxApplication).ApplicationInitialized();

            // Init mes setup
            // Mvx.IoCProvider.Resolve<IMesThemeManager>();

#warning fix style
            //WindowCloseButtonStyle = Application.Current.Resources.MergedDictionaries
            //WindowCloseButtonStyle = "{DynamicResource MetroWindowButtonStyle}"
            //WindowMinButtonStyle = "{DynamicResource MetroWindowButtonStyle}"
            //WindowMaxButtonStyle = "{DynamicResource MetroWindowButtonStyle}"
        }
    }

    private void MesWindow_Unloaded(object sender, RoutedEventArgs e)
    {
        ViewModel?.ViewDisappearing();
        ViewModel?.ViewDisappeared();
        ViewModel?.ViewDestroy();
    }

    /// <summary>
    /// Load inital settings if possible
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void MesWindow_Loaded(object sender, RoutedEventArgs e)
    {
        string blueTheme = "MesBlueTheme";

        // Get main theme property if possible
        string themeName = Properties.Settings.Default.ThemeName;
        if (String.IsNullOrEmpty(themeName)) themeName = blueTheme;

#warning Fix Theme
        // Set theme from name
        IMesThemeManager manager = MvxHost.Current?.Services.GetRequiredService<IMesThemeManager>();
        IMesTheme theme = manager.Themes.FirstOrDefault(x => x.GetType().Name == themeName);

        // Set to defualt if missing or error
        theme ??= manager.Themes.First(x => x.GetType().Name == themeName);

        manager.SetCurrentTheme(theme.Name);

        ViewModel?.ViewAppearing();
        ViewModel?.ViewAppeared();
    }
}

public class MesWindow<TViewModel> : MesWindow, IMvxWpfView<TViewModel> where TViewModel : class, IMvxViewModel
{
    public new TViewModel ViewModel
    {
        get => (TViewModel)base.ViewModel;
        set => base.ViewModel = value;
    }

    MvxFluentBindingDescriptionSet<IMvxWpfView<TViewModel>, TViewModel> IMvxWpfView<TViewModel>.CreateBindingSet() => 
        this.CreateBindingSet<IMvxWpfView<TViewModel>, TViewModel>();
}
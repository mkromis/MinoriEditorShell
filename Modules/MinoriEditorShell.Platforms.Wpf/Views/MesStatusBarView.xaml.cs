using Microsoft.Extensions.DependencyInjection;
using MinoriEditorShell.Services;
using MvvmCross;
using MvvmCross.Hosting;
using System.Windows.Controls;

namespace MinoriEditorShell.Platforms.Wpf.Views;

/// <summary>
/// Interaction logic for StatusBarView.xaml
/// </summary>
public partial class MesStatusBarView : UserControl
{
    public MesStatusBarView()
    {
        InitializeComponent();

        // for Design Editor
        DataContext = MvxHost.Current?.Services.GetRequiredService<IMesStatusBar>();
    }
}
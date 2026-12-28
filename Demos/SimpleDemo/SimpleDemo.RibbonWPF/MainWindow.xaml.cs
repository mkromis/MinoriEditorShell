using MinoriEditorShell.Services;
using MvvmCross;

namespace SimpleDemo.RibbonWpfCore
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow
    {
        public MainWindow()
        {
            InitializeComponent();

#warning fix theme
            //Mvx.IoCProvider.Resolve<IMesThemeManager>().SetCurrentTheme("Blue");
        }
    }
}
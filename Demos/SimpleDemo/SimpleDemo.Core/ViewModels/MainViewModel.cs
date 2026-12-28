using Microsoft.Extensions.Logging;
using MinoriEditorShell.Services;
using MvvmCross;
using MvvmCross.Commands;
using MvvmCross.Logging;
using MvvmCross.Navigation;
using MvvmCross.ViewModels;
using System;
using System.Windows.Input;

namespace SimpleDemo.Core.ViewModels
{
    public class MainViewModel : MvxViewModel
    {
        public MainViewModel(IMvxNavigationService navigationService)
        {
            NavigationService = navigationService;

#warning Fix title
            //Mvx.IoCProvider.Resolve<IMesWindow>().Title =
            //    $"Simple Demo v{typeof(App).Assembly.GetName().Version.ToString(3)}";
        }

        public IMvxNavigationService NavigationService { get; }
        public ICommand SettingsCommand => null; // throw new NotImplementedException(); //Mvx.IoCProvider.Resolve<IMesSettingsManager>().ShowCommand;
        public ICommand TipCalcCommand => new MvxCommand(() => NavigationService.Navigate<TipViewModel>());
    }
}
using Microsoft.Extensions.Logging;
using MinoriEditorShell.Services;
using MvvmCross.Commands;
using MvvmCross.Navigation;
using MvvmCross.ViewModels;
using System;
using System.Windows.Input;

namespace SimpleDemo.Core.ViewModels;

public class MainViewModel(ILoggerFactory loggerFactory, IMvxNavigationService navigationService, IMesSettingsManager settingsManager) : MvxNavigationViewModel(loggerFactory, navigationService)
{
    public ICommand SettingsCommand => settingsManager.ShowCommand;
    public ICommand TipCalcCommand => new MvxCommand(() => NavigationService.Navigate<TipViewModel>());
}
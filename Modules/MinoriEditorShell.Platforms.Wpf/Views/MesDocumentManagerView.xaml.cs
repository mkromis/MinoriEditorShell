using AvalonDock.Controls;
using Microsoft.Extensions.DependencyInjection;
using MinoriEditorShell.Services;
using MinoriEditorShell.ViewModels;
using MvvmCross;
using MvvmCross.Hosting;
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Media;

namespace MinoriEditorShell.Platforms.Wpf.Views
{
    public partial class MesDocumentManagerView : IMesDocumentManagerView
    {
        public MesDocumentManagerView()
        {
            InitializeComponent();

            try
            {
                // Get the IMesDocumentManager from the MvxHost's service provider, is there a better way to get this service?
                IMesDocumentManager manager = MvxHost.Current?.Services.GetRequiredService<IMesDocumentManager>();
                manager.ManagerView = this;
                DataContext = manager;
            }
            catch { }
        }

        public void LoadLayout(
            Stream stream,
            Action<IMesTool> addToolCallback,
            Action<IMesDocument> addDocumentCallback,
            Dictionary<String, IMesLayoutItem> itemsState) =>
            MesLayoutUtility.LoadLayout(Manager, stream, addDocumentCallback, addToolCallback, itemsState);

        public void SaveLayout(Stream stream) => MesLayoutUtility.SaveLayout(Manager, stream);

        private void OnManagerLayoutUpdated(Object sender, EventArgs e) => UpdateFloatingWindows();

        public void UpdateFloatingWindows()
        {
            Window mainWindow = Window.GetWindow(this);
            if (mainWindow != null)
            {
                ImageSource mainWindowIcon = mainWindow.Icon;
                Boolean showFloatingWindowsInTaskbar = ((MesDocumentManagerViewModel)DataContext).ShowFloatingWindowsInTaskbar;
                foreach (LayoutFloatingWindowControl window in Manager?.FloatingWindows)
                {
                    window.Icon = mainWindowIcon;
                    window.ShowInTaskbar = showFloatingWindowsInTaskbar;
                }
            }
        }
    }
}
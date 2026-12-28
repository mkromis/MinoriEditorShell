using Microsoft.Extensions.Logging;
using MinoriEditorShell.Helpers;
using MinoriEditorShell.Messages;
using MinoriEditorShell.Services;
using MvvmCross;
using MvvmCross.Base;
using MvvmCross.Logging;
using MvvmCross.Plugin.Messenger;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace MinoriEditorShell.Platforms.Wpf.Services
{
    public class MesThemeManager : IMesThemeManager
    {
        private readonly ILogger<MesThemeManager> _log;

        // IOC
        private readonly IMvxMessenger _messenger;
        private readonly IMvxMainThreadAsyncDispatcher _threadAsyncDispatcher;

        /// <summary>
        /// Local theme menager
        /// </summary>
        /// <param name="messenger"></param>
        public MesThemeManager(IMvxMessenger messenger, IMvxMainThreadAsyncDispatcher threadAsyncDispatcher)
        {
            // Resolve logger manually, Don't force user to have logger
            _log = MvxLogHost.GetLog<MesThemeManager>();
            _messenger = messenger;
            _threadAsyncDispatcher = threadAsyncDispatcher;

            Themes = TypeHelper.GetAll<IMesTheme>();

            _messenger.Subscribe<MesSettingsChangedMessage>((x) =>
            {
                if (x.Name == "ThemeName")
                {
                    SetCurrentTheme(x.Name);
                }
            });
        }

        public IMesTheme CurrentTheme { get; private set; }
        public IEnumerable<IMesTheme> Themes { get; private set; }

        // Needed for Interface
        public Boolean SetCurrentTheme(String name) => SetCurrentTheme(name, true);

        public Boolean SetCurrentTheme(String name, Boolean applySetting)
        {
            try
            {
                // Find theme for name
                IMesTheme theme = Themes.FirstOrDefault(x => x.Name == name);
                if (theme == null) { return false; }
                CurrentTheme = theme;

                // Setup asnc info
                _threadAsyncDispatcher.ExecuteOnMainThreadAsync(() =>
                {
                    // Setup app style
                    ResourceDictionary appTheme =
                        Application.Current.Resources.MergedDictionaries.Count > 0
                        ? Application.Current.Resources.MergedDictionaries[0] : null;

                    if (appTheme == null)
                    {
                        appTheme = [];
                        Application.Current.Resources.MergedDictionaries.Add(appTheme);
                    }

                    try { 
                        appTheme.BeginInit();

                        appTheme.MergedDictionaries.Clear();
                        foreach (Uri uri in theme.ApplicationResources)
                        {
                            ResourceDictionary newDict = new() { Source = uri };
                            appTheme.MergedDictionaries.Add(newDict);
                        }
                        appTheme.EndInit();
                    } catch (Exception ex)
                    {
                        _log?.LogError(ex, "Error applying theme: {Name} resources", name);
                    }
                });

                _log?.LogInformation("Theme set to {name}", name);

                // publish event
                _messenger.Publish(new MesThemeChangeMessage(this, CurrentTheme.Name));

                if (applySetting)
                {
                    Properties.Settings.Default.ThemeName = CurrentTheme.GetType().Name;
                    Properties.Settings.Default.Save();
                }

                return true;
            }
            catch (Exception e)
            {
                _log?.LogInformation(e, "Log Theme Setting");
                return false;
            }
        }
    }
}
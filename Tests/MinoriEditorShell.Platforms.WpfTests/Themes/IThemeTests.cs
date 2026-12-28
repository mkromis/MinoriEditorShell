using Microsoft.VisualStudio.TestTools.UnitTesting;
using MinoriEditorShell.Platforms.Wpf.Services;
using MinoriEditorShell.Services;
using MvvmCross.Tests;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MinoriEditorShell.Platforms.Wpf.Themes.Tests
{
    [TestClass()]
    public class IThemeTests : MvxIoCSupportingTest
    {
        [TestMethod, Ignore("Update needed")]
        public void GetAllThemesTest()
        {
            Setup();

            IMesThemeManager themeManager = Ioc.Resolve<IMesThemeManager>();

            IEnumerable<IMesTheme> themes = themeManager.Themes;
            Assert.AreEqual(3, themes.Count());

            IMesTheme blue = themes.First(x => x.Name.Contains("Blue"));
            Assert.AreEqual(1, blue.ApplicationResources.Count());
        }

        [TestMethod, Ignore("Update needed")]
        public void NoRibbonTest()
        {
            Setup();

            MesBlueTheme blue = new();
            Assert.AreEqual(1, blue.ApplicationResources.Count());
        }

        protected override void AdditionalSetup()
        {
            String _ = System.IO.Packaging.PackUriHelper.UriSchemePack;
            //new MvvmCross.Plugin.Messenger.Plugin().Load(Ioc);

            // register necessary interfaces
            //Ioc.ConstructAndRegisterSingleton<IMesThemeManager, MesThemeManager>();
            throw new NotImplementedException();
        }
    }
}
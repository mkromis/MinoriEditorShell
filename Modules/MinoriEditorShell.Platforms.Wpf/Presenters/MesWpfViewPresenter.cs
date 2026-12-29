using Microsoft.Extensions.Logging;
using MinoriEditorShell.Services;
using MvvmCross.Platforms.Wpf.Presenters;
using MvvmCross.Platforms.Wpf.Presenters.Attributes;
using MvvmCross.ViewModels;
using MvvmCross.Views;
using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace MinoriEditorShell.Platforms.Wpf.Presenters;

/// <summary>
/// Main presenter that allows document and tools to naviage to MesDocumentController
/// </summary>
public class MesWpfViewPresenter : MvxWpfViewPresenter, IMvxWpfViewPresenter
{
    private readonly ILogger<MesWpfViewPresenter> _log;
    private readonly IMesDocumentManager _documentManager;

    /// <summary>
    /// Main constructor for the presenter, this gets the main window.
    /// </summary>
    /// <param name="mainWindow">The main window of the application. Filled by IoC</param>
    /// <param name="documentManager">The document manager service. Filled by IoC</param>
    /// <param name="log">The logger instance. Filled by IoC</param>
    public MesWpfViewPresenter(ContentControl mainWindow, IMesDocumentManager documentManager, ILogger<MesWpfViewPresenter> log) : base(mainWindow)
    {
        _documentManager = documentManager;
        _log = log;
        _log?.LogTrace("Setup: Creating Presenter");
    }

    /// <summary>
    /// This gets called when navigation to view model happens.
    /// Depending on what the type is, will define where the class goes.
    /// Either to MesDocumentManager or main view if not a IMesDocument or IMesTool
    /// </summary>
    /// <param name="element">The framework element to be displayed.</param>
    /// <param name="attribute">The content presentation attribute.</param>
    /// <param name="request">The view model request.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains a boolean indicating whether the view was successfully shown.</returns>
    protected override async Task<Boolean> ShowContentView(FrameworkElement element, MvxContentPresentationAttribute attribute, MvxViewModelRequest request)
    {
        // Everything that passes here should be a view
        IMvxView view = element as IMvxView;

        // from which we can now get the view model.
        switch (view.ViewModel)
        {
            case IMesDocument document:
                // Try to set view, this is needed for DocumentManager
                IMesDocument docViewModel = (IMesDocument)view.ViewModel;
                docViewModel.View = view; // Needed for Binding with AvalonDock

                // Add to manager model
                _documentManager.Documents.Add(docViewModel);
                _log?.LogTrace("Add {document} to IMesDocumentManager.Documents", document);
                return true;

            case IMesTool tool:
                // Try to set view, this is needed for DocumentManager
                IMesTool toolViewModel = (IMesTool)view.ViewModel;
                toolViewModel.View = view; // Needed for Binding with AvalonDock

                // Add to manager model
                _documentManager.Tools.Add(toolViewModel);
                _log?.LogTrace("Add {tool} to IDocumentManager.Tools", tool);
                return true;

            default:
                _log?.LogTrace("Passing to parent {ViewModel}", view.ViewModel);
                return await base.ShowContentView(element, attribute, request);
        }
    }
}
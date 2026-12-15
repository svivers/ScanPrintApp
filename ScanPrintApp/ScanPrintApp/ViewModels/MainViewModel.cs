using ReactiveUI;
using ReactiveUI.Fody.Helpers;
using ScanPrintApp.Models.Application;
using System.Reactive;

namespace ScanPrintApp.ViewModels;

public class MainViewModel : ViewModelBase
{
    private readonly MainModel m_model;

    public MainViewModel()
    {
        m_model = new MainModel();

        GoToPrintCommand = ReactiveCommand.Create(GoToPrint);
        GoToScanCommand = ReactiveCommand.Create(GoToScan);
        GoToAboutCommand = ReactiveCommand.Create(GoToAbout);
        GoToScan();
    }

    public ReactiveCommand<Unit, Unit> GoToPrintCommand { get; }
    public ReactiveCommand<Unit, Unit> GoToScanCommand { get; }
    public ReactiveCommand<Unit, Unit> GoToAboutCommand { get; }
    [Reactive] public ViewModelBase LeftSideView { get; set; }
    [Reactive] public ViewModelBase RightSideView { get; set; }
    [Reactive] public string Title { get; set; }

    private void GoToPrint()
    {
        LeftSideView?.Dispose();
        RightSideView?.Dispose();
        LeftSideView = new PrintViewModel(m_model);
        RightSideView = new HistoryViewModel(m_model);
        Title = "Print";
    }

    private void GoToScan()
    {
        LeftSideView?.Dispose();
        RightSideView?.Dispose();
        LeftSideView = new ScanViewModel(m_model);
        RightSideView = new HistoryViewModel(m_model);
        Title = "Scan";
    }

    private void GoToAbout()
    {
        return; // no view yet
        LeftSideView?.Dispose();

        Title = "About";
    }

    public override void Dispose()
    {

    }
}

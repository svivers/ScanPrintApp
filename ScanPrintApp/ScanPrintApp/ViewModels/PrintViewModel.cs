using System.Collections.ObjectModel;
using System.Net;
using System.Reactive;
using DynamicData;
using ReactiveUI;
using ReactiveUI.Fody.Helpers;
using ScanPrintApp.Models;
using ScanPrintApp.Models.Application;
using ScanPrintApp.Models.DataMatrix.GS1.UnholyMark;

namespace ScanPrintApp.ViewModels;

public class PrintViewModel : ViewModelBase
{
    private readonly MainModel m_model;

    public PrintViewModel(MainModel model)
    {
        m_model = model;
        PrintCommand = ReactiveCommand.Create(Print);
        RemoveFromQueueCommand = ReactiveCommand.Create<MarkingCode>(RemoveFromQueue);
        PrintQueue = new ObservableCollection<MarkingCode>(model.PrintQueue);
        m_model.OnPrintQueueChanged += UpdatePrintQueue;
        m_model.OnPrintResult += HandlePrintResult;
    }

    public ReactiveCommand<Unit, Unit> PrintCommand { get; }
    public ReactiveCommand<MarkingCode, Unit> RemoveFromQueueCommand { get; }
    public ObservableCollection<MarkingCode> PrintQueue { get; }
    [Reactive] public string PrinterIPText { get; set; } = "192.168.10.204";
    [Reactive] public string PrinterPortText { get; set; } = "9100";
    [Reactive] public string UserMessage { get; set; }

    public override void Dispose()
    {
        m_model.OnPrintQueueChanged -= UpdatePrintQueue;
        m_model.OnPrintResult -= HandlePrintResult;
    }

    private void Print()
    {
        if (!IPAddress.TryParse(PrinterIPText, out IPAddress ip))
        {
            UserMessage = "invalid ip";
            return;
        }

        if (!int.TryParse(PrinterPortText, out int port) && port < 65000)
        {
            UserMessage = "invalid port";
            return;
        }

        VoidResult<string> result = m_model.RequestPrint(ip, port);

        if (result.IsError)
            UserMessage = result.Error;
        else
            UserMessage = "Printing...";
    }

    private void RemoveFromQueue(MarkingCode mark)
    {
        m_model.RemoveFromQueue(mark);
    }

    private void UpdatePrintQueue()
    {
        PrintQueue.Clear();
        PrintQueue.AddRange(m_model.PrintQueue);
    }

    private void HandlePrintResult(VoidResult<string> result)
    {
        if (result.IsError)
            UserMessage = result.Error;
        else
            UserMessage = "Successfully sent to printer";
    }
}
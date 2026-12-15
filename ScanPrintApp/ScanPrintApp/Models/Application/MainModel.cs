using ScanPrintApp.Models.DataMatrix.GS1.UnholyMark;
using ScanPrintApp.Models.DataMatrix.GS1.UnholyMark.Serialization;
using ScanPrintApp.Models.Printing;
using System;
using System.Collections.Generic;
using System.Net;

namespace ScanPrintApp.Models.Application;

// pretty short
public class MainModel : IDisposable
{
    private readonly List<MarkingCode> m_scannedCodes;
    private readonly List<MarkingCode> m_printQueue;
    private readonly MarkingCodeSerializer m_serializer;
    private readonly PrinterConnection m_printer;

    public MainModel()
    {
        m_printQueue = new List<MarkingCode>();
        m_scannedCodes = new List<MarkingCode>();
        m_serializer = new MarkingCodeSerializer();
        m_printer = new PrinterConnection();
        m_printer.OnPrintResult += HandlePrintResult;
    }

    public IReadOnlyList<MarkingCode> ScannedCodes => m_scannedCodes;
    public IReadOnlyList<MarkingCode> PrintQueue => m_printQueue;
    public event Action OnScannedCodesChanged;
    public event Action OnPrintQueueChanged;
    public event Action<VoidResult<string>> OnPrintResult;

    public Result<MarkingCode, string> ReceiveScan(string text)
    {
        Result<MarkingCode, string> result = m_serializer.Deserialize(text);

        if (result.IsValid)
        {
            m_scannedCodes.Add(result.Value);
            OnScannedCodesChanged?.Invoke();
            return result.Value;
        }

        return result.Error;
    }

    public void AddToQueue(MarkingCode mark)
    {
        m_printQueue.Add(mark);
        OnPrintQueueChanged?.Invoke();
    }

    public void RemoveFromQueue(MarkingCode mark)
    {
        m_printQueue.Remove(mark);
        OnPrintQueueChanged?.Invoke();
    }

    public VoidResult<string> RequestPrint(IPAddress ip, int port)
    {
        return m_printer.RequestPrint(ip, port, m_printQueue.ToArray());
    }

    public void Dispose()
    {
        m_printer.OnPrintResult -= OnPrintResult;
    }

    private void HandlePrintResult(VoidResult<string> result)
    {
        OnPrintResult?.Invoke(result);
    }
}


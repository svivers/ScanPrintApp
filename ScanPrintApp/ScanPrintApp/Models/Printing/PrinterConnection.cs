using ScanPrintApp.Models.DataMatrix.GS1.UnholyMark;
using ScanPrintApp.Models.DataMatrix.GS1.UnholyMark.Serialization;
using ScanPrintApp.Models.Zpller;
using ScanPrintApp.Models.Zpller.Templates;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace ScanPrintApp.Models.Printing;
public class PrinterConnection
{
    private readonly MarkingCodeSerializer m_serializer;
    private readonly ZplPage m_zplTemplate;
    private string m_zpl;
    private TcpClient m_client;
    private bool m_isBusy;

    public PrinterConnection()
    {
        m_serializer = new MarkingCodeSerializer();
        m_zplTemplate = ZplPage.Create()
            .Add(new TextFieldTemplate(() => CurrentText, new Position(150, 50), new Font(FontType.Bold, 20, 20), 380))
            .Add(new DataMatrixTemplate(() => CurrentlySerializedMark, new Position(150, 200), Orientation.Right, 5))
            .Build();
    }

    private string CurrentlySerializedMark = string.Empty;
    private string CurrentText = string.Empty;

    public event Action<VoidResult<string>> OnPrintResult;

    public VoidResult<string> RequestPrint(IPAddress ip, int port, IReadOnlyList<MarkingCode> codes)
    {
        if (codes.Count == 0)
            return ErrorCodes.Print.QUEUE_IS_EMPTY;

        if (m_isBusy)
            return ErrorCodes.Print.IS_BUSY;

        m_isBusy = true;
        m_client = new TcpClient();
        m_zpl = CreateZplString(codes);
        m_client.BeginConnect(ip, port, BeginSendData, null);
        return VoidResult<string>.Valid();
    }

    private void BeginSendData(IAsyncResult result)
    {
        if (!m_client.Connected)
        {
            OnPrintResult?.Invoke(ErrorCodes.Print.CONNECTION_ISSUE);
            m_isBusy = false;
            return;
        }

        byte[] data = Encoding.UTF8.GetBytes(m_zpl);
        using NetworkStream stream = m_client.GetStream();
        stream.BeginWrite(data, 0, data.Length, CloseConnection, null);
    }

    private void CloseConnection(IAsyncResult result)
    {
        if (!m_client.Connected)
            OnPrintResult?.Invoke(ErrorCodes.Print.CONNECTION_ISSUE);
        else
            OnPrintResult?.Invoke(VoidResult<string>.Valid());

        m_client.Close();
        m_isBusy = false;
    }

    private string CreateZplString(IReadOnlyList<MarkingCode> codes)
    {
        StringBuilder builder = new StringBuilder();

        foreach (MarkingCode code in codes)
        {
            CurrentlySerializedMark = m_serializer.Serialize(code);
            CurrentText = CurrentlySerializedMark.Replace(AI.GS, "<GS>");
            builder.Append(m_zplTemplate.GetZpl());
        }

        return builder.ToString();
    }
}
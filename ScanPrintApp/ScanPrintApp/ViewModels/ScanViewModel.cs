using ReactiveUI;
using ReactiveUI.Fody.Helpers;
using System.Reactive;
using ScanPrintApp.Models;
using ScanPrintApp.Models.Application;
using ScanPrintApp.Models.DataMatrix.GS1.UnholyMark;
using System.Text;
using System;

namespace ScanPrintApp.ViewModels
{
    public class ScanViewModel : ViewModelBase
    {
        private readonly MainModel m_model;

        public ScanViewModel(MainModel model)
        {
            m_model = model;
            ReceiveScanCommand = ReactiveCommand.Create(ReceiveScan);
        }

        public ReactiveCommand<Unit, Unit> ReceiveScanCommand { get; }
        [Reactive] public string TextInput { get; set; } = string.Empty;
        [Reactive] public string UserMessage { get; set; } = string.Empty;

        public override void Dispose()
        {
            
        }

        private void ReceiveScan()
        {
            Result<MarkingCode, string> result = m_model.ReceiveScan(TextInput);
            TextInput = string.Empty;

            if (result.IsError)
                UserMessage = result.Error;
            else
                UserMessage = GetMarkingCodeInfo(result.Value);
        }

        private string GetMarkingCodeInfo(MarkingCode mark)
        {
            StringBuilder builder = new StringBuilder();
            builder.Append("GTIN: ");
            builder.Append(mark.Identifier.GTIN.AsString);
            builder.Append("\n");
            builder.Append("Serial: ");
            builder.Append(mark.Identifier.Serial.AsString);
            builder.Append("\n\n");
            builder.Append("IsCryptoShort: ");
            builder.Append(mark.Tail.IsShort);
            builder.Append("\n");
            builder.Append("CryptoKey: ");
            builder.Append(mark.Tail.KeyAsString);

            if (!mark.Tail.IsShort)
            {
                builder.Append("\n");
                builder.Append("CryptoValue: ");
                builder.Append(mark.Tail.ValueAsString);
            }

            builder.Append("\n\n");
            builder.Append("HasOptionalFields: ");
            builder.Append(mark.HasOptionalFields);
            
            for (int i = 0; i < mark.OptionalFields.Count; i++)
            {
                builder.Append("\n");
                builder.Append(mark.OptionalFields[i].Type.Ai);
                builder.Append(": ");
                builder.Append(mark.OptionalFields[i].AsString);
            }
            
            return builder.ToString();
        }
    }
}

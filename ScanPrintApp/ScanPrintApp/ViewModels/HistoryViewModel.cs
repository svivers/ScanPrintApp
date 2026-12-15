using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Reactive;
using DynamicData;
using ReactiveUI;
using ScanPrintApp.Models.Application;
using ScanPrintApp.Models.DataMatrix.GS1.UnholyMark;

namespace ScanPrintApp.ViewModels
{
    public class HistoryViewModel : ViewModelBase
    {
        private MainModel m_model;

        public HistoryViewModel(MainModel model)
        {
            m_model = model;
            AddToQueueCommand = ReactiveCommand.Create<MarkingCode>(AddToQueue);
            ScannedCodes = new ObservableCollection<MarkingCode>(model.ScannedCodes);
            model.OnScannedCodesChanged += UpdateScannedCodes;
        }

        public ReactiveCommand<MarkingCode, Unit> AddToQueueCommand { get; }
        public ObservableCollection<MarkingCode> ScannedCodes { get; }

        private void AddToQueue(MarkingCode mark)
        {
            m_model.AddToQueue(mark);
        }

        private void UpdateScannedCodes()
        {
            ScannedCodes.Clear();
            ScannedCodes.AddRange(m_model.ScannedCodes);
        }

        public override void Dispose()
        {
            m_model.OnScannedCodesChanged -= UpdateScannedCodes;
        }
    }
}

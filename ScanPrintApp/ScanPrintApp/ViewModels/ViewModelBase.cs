using ReactiveUI;
using System;

namespace ScanPrintApp.ViewModels;

public abstract class ViewModelBase : ReactiveObject, IDisposable
{
    public abstract void Dispose();
}

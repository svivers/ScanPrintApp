using System;

namespace ScanPrintApp.Models.FluentParsing;

public interface ISplit<TId, TValue>
{
    SplitResult Split(ReadOnlyMemory<TValue> data, int offset, Action<Field<TId, TValue>> OnSplit);
}

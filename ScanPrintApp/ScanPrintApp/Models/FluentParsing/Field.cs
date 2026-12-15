using System;

namespace ScanPrintApp.Models.FluentParsing;

public readonly struct Field<TId, TValue>
{
    public readonly TId Id;
    public readonly ReadOnlyMemory<TValue> Value;

    public Field(TId id, ReadOnlyMemory<TValue> value)
    {
        Id = id;
        Value = value;
    }
}
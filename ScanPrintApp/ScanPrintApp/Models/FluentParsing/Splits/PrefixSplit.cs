using System;
using System.Collections.Generic;

namespace ScanPrintApp.Models.FluentParsing.Splits;

public class PrefixSplit<TId, TValue> : ISplit<TId, TValue>
{
    private readonly TId m_id;
    private readonly ReadOnlyMemory<TValue> m_prefix;
    private readonly int m_length;

    public PrefixSplit(TId id, ReadOnlyMemory<TValue> prefix, int lengthAfterPrefix)
    {
        if (prefix.IsEmpty)
            throw new ArgumentException("Can not be empty", nameof(prefix));

        if (lengthAfterPrefix < 0)
            throw new ArgumentOutOfRangeException(nameof(lengthAfterPrefix));

        m_prefix = prefix;
        m_length = lengthAfterPrefix;
        m_id = id;
    }

    public SplitResult Split(ReadOnlyMemory<TValue> data, int offset, Action<Field<TId, TValue>> OnSplit)
    {
        int start = Utils.FindIndex(data.Span, m_prefix.Span, offset);
        int end = start + m_prefix.Length + m_length;

        if (start < 0)
            return SplitResult.Fail(offset);

        if (end > data.Length)
            end = data.Length;

        OnSplit(new Field<TId, TValue>(m_id, data.Slice(start, end - start)));
        return SplitResult.Success(offset, start, end);
    }

}
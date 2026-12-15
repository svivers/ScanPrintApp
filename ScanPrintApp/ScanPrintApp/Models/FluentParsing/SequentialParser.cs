using System;
using System.Collections.Generic;

namespace ScanPrintApp.Models.FluentParsing;

/*
public class SequentialParser<TId, TValue>
{
    private readonly IReadOnlyList<(ISplit<TValue>, TId)> m_splits;

    private SequentialParser(IReadOnlyList<(ISplit<TValue>, TId)> splits)
    {
        m_splits = splits;
    }

    public static Builder Create()
    {
        return new Builder();
    }

    public List<Field<TId, TValue>> Parse(ReadOnlyMemory<TValue> data)
    {
        int offset = 0;
        List<Field<TId, TValue>> result = new List<Field<TId, TValue>>();

        for (int i = 0; i < m_splits.Count; i++)
        {
            offset = m_splits[i].Item1.Split(data, offset, out ReadOnlyMemory<TValue> value);

            if (!value.IsEmpty)
                result.Add(new Field<TId, TValue>(m_splits[i].Item2, value));
        }

        return result;
    }

    public class Builder
    {
        private readonly List<(ISplit<TValue>, TId)> m_splits;

        public Builder()
        {
            m_splits = new List<(ISplit<TValue>, TId)>();
        }

        public Builder Add(TId id, ISplit<TValue> split)
        {
            // should i allow name collisions or should i not hmmmm..
            m_splits.Add((split, id));
            return this;
        }

        public SequentialParser<TId, TValue> Build()
        {
            return new SequentialParser<TId, TValue>(m_splits);
        }
    }
}

*/
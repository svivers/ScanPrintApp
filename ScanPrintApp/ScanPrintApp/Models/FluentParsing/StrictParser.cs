using System;
using System.Collections.Generic;

namespace ScanPrintApp.Models.FluentParsing;

public class StrictParser<TId, TValue>
{
    private readonly IReadOnlyList<ISplit<TId, TValue>> m_splits;

    public static Builder Create() => new Builder();

    private StrictParser(IReadOnlyList<ISplit<TId, TValue>> splits)
    {
        m_splits = splits;
    }

    public bool TryParse(ReadOnlyMemory<TValue> data, out List<Field<TId, TValue>> fields)
    {
        int currentOffset = 0;
        List<Field<TId, TValue>> result = new List<Field<TId, TValue>>(m_splits.Count);
        fields = result;
        Action<Field<TId, TValue>> HandleSplit = (Field<TId, TValue> field) => 
        {
            result.Add(field);
        };

        for (int i = 0; i < m_splits.Count; i++)
        {
            SplitResult splitResult = m_splits[i].Split(data, currentOffset, HandleSplit);

            if (splitResult.IsFail)
                return false;

            if (splitResult.SplitStart != currentOffset)
                return false;

            currentOffset = splitResult.SplitEnd;
        }

        return true;
    }

    public class Builder
    {
        private List<ISplit<TId, TValue>> m_splits;

        public Builder() => m_splits = new List<ISplit<TId, TValue>>();

        public StrictParser<TId, TValue> Build() => new StrictParser<TId, TValue>(m_splits);

        public Builder Add(ISplit<TId, TValue> split)
        {
            m_splits.Add(split);
            return this;
        }
    }
}


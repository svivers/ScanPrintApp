using System;
using System.Collections.Generic;

namespace ScanPrintApp.Models.DataMatrix.GS1.UnholyMark
{
    public class MarkingCode
    {
        private readonly IdentificationCode m_identifier;
        private readonly CryptoTail m_tail;
        private readonly IReadOnlyList<IOptionalField> m_optionalFields;

        public MarkingCode(IdentificationCode identifier, CryptoTail tail)
            : this(identifier, tail, Array.Empty<IOptionalField>())
        { }

        public MarkingCode(IdentificationCode identifier, CryptoTail tail, IReadOnlyList<IOptionalField> optionalFields)
        {
            m_identifier = identifier;
            m_tail = tail;
            m_optionalFields = optionalFields;
        }

        public IdentificationCode Identifier => m_identifier;
        public CryptoTail Tail => m_tail;
        public IReadOnlyList<IOptionalField> OptionalFields => m_optionalFields;
        public bool HasOptionalFields => m_optionalFields.Count > 0;
    }
}

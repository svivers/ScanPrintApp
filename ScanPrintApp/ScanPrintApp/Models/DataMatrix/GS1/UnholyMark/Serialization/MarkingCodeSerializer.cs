using System;
using System.Collections.Generic;
using System.Text;
using ScanPrintApp.Models.FluentParsing;
using ScanPrintApp.Models.FluentParsing.Splits;

namespace ScanPrintApp.Models.DataMatrix.GS1.UnholyMark.Serialization;

public class MarkingCodeSerializer
{
    private const int GTIN_LENGTH = 14;
    private const int WEIGHT_LENGTH = 6;
    private const int LENGTH_TILL_THE_END = 1000;
    private readonly StrictParser<FieldType, char> m_parser;

    public MarkingCodeSerializer()
    {
        ISplit<FieldType, char> gtinSplit = new PrefixSplit<FieldType, char>(FieldType.GTIN, AI.GTIN.AsMemory(), GTIN_LENGTH);
        gtinSplit = new TrimSplit<FieldType, char>(gtinSplit, AI.GTIN.Length, 0);
        
        ISplit<FieldType, char> serialSplit = new BetweenSplit<FieldType, char>(FieldType.Serial, AI.SERIAL.AsMemory(), AI.GS.AsMemory());
        serialSplit = new TrimSplit<FieldType, char>(serialSplit, AI.SERIAL.Length, AI.GS.Length);

        ISplit<FieldType, char> cryptoKeySplit = new BetweenSplit<FieldType, char>(FieldType.CryptoKey, AI.CRYPTO_KEY.AsMemory(), AI.GS.AsMemory());
        cryptoKeySplit = new TrimSplit<FieldType, char>(cryptoKeySplit, AI.CRYPTO_KEY.Length, AI.GS.Length);

        ISplit<FieldType, char> cryptoShortSplit = new BetweenSplit<FieldType, char>(FieldType.CryptoShort, AI.CRYPTO_SHORT.AsMemory(), AI.GS.AsMemory());
        cryptoShortSplit = new TrimSplit<FieldType, char>(cryptoShortSplit, AI.CRYPTO_SHORT.Length, AI.GS.Length);

        ISplit<FieldType, char> cryptoValueSplit = new BetweenSplit<FieldType, char>(FieldType.CryptoValue, AI.CRYPTO_VALUE.AsMemory(), AI.GS.AsMemory());
        cryptoValueSplit = new TrimSplit<FieldType, char>(cryptoValueSplit, AI.CRYPTO_VALUE.Length, AI.GS.Length);

        ISplit<FieldType, char> cryptoShortEnd = new PrefixSplit<FieldType, char>(FieldType.CryptoShort, AI.CRYPTO_SHORT.AsMemory(), LENGTH_TILL_THE_END);
        cryptoShortEnd = new TrimSplit<FieldType, char>(cryptoShortEnd, AI.CRYPTO_SHORT.Length, 0);

        ISplit<FieldType, char> cryptoValueEnd = new PrefixSplit<FieldType, char>(FieldType.CryptoValue, AI.CRYPTO_VALUE.AsMemory(), LENGTH_TILL_THE_END);
        cryptoValueEnd = new TrimSplit<FieldType, char>(cryptoValueEnd, AI.CRYPTO_VALUE.Length, 0);

        ISplit<FieldType, char> weightEnd = new PrefixSplit<FieldType, char>(FieldType.Weight, AI.WEIGHT.AsMemory(), WEIGHT_LENGTH);
        weightEnd = new TrimSplit<FieldType, char>(weightEnd, AI.WEIGHT.Length, 0);

        // 91 + 92
        // 91 + 92 + 3103
        // 93
        // 93 + 3103

        ISplit<FieldType, char> end = TrySplit<FieldType, char>.Create()
            .Add(SplitSequence<FieldType, char>.Create().Add(cryptoShortSplit).Add(weightEnd).Build())
            .Add(SplitSequence<FieldType, char>.Create().Add(cryptoKeySplit).Add(cryptoValueSplit).Add(weightEnd).Build())
            .Add(SplitSequence<FieldType, char>.Create().Add(cryptoKeySplit).Add(cryptoValueEnd).Build())
            .Add(cryptoShortEnd)
            .Build();

        m_parser = StrictParser<FieldType, char>.Create()
            .Add(gtinSplit)
            .Add(serialSplit)
            .Add(end)
            .Build();
    }

    public Result<MarkingCode, string> Deserialize(string str)
    {
        GTIN? gtin = null;
        CryptoTail? tail = null;
        IdentificationCode? identifier = null;
        List<IOptionalField> optionalFields = new List<IOptionalField>();
        IOptionalField optional;

        if (!m_parser.TryParse(str.AsMemory(), out List<Field<FieldType, char>> fields))
            return ErrorCodes.Mark.Serialization.INVALID_INPUT;

        for (int i = 0; i < fields.Count; i++)
        {
            switch (i)
            {
                case 0:
                    if (fields[i].Id != FieldType.GTIN)
                        return ErrorCodes.Mark.Serialization.INVALID_INPUT + "AT GTIN";

                    if (!GTIN.TryParse(fields[i].Value.ToString(), out gtin))
                        return ErrorCodes.Mark.Serialization.ILLEGAL_CHARACTERS + " AT GTIN";
                    break;
                case 1:
                    if (fields[i].Id != FieldType.Serial)
                        return ErrorCodes.Mark.Serialization.INVALID_INPUT + " AT SERIAL";

                    if (string.IsNullOrEmpty(fields[i].Value.ToString()))
                        return ErrorCodes.Mark.Serialization.NULL_OR_EMPTY_INPUT + " AT SERIAL";

                    if (!AllowedCharacters.IsAllowed(fields[i].Value.Span))
                        return ErrorCodes.Mark.Serialization.ILLEGAL_CHARACTERS + " AT SERIAL";

                    if (gtin != null)
                        identifier = new IdentificationCode(gtin, new SerialNumber(fields[i].Value.ToString()));
                    break;
                case 2:
                    if (fields[i].Id == FieldType.CryptoShort)
                    {
                        if (string.IsNullOrEmpty(fields[i].Value.ToString()))
                            return ErrorCodes.Mark.Serialization.NULL_OR_EMPTY_INPUT + " AT CRYPTO SHORT";

                        if (!AllowedCharacters.IsAllowed(fields[i].Value.Span))
                            return ErrorCodes.Mark.Serialization.ILLEGAL_CHARACTERS + " AT CRYPTO SHORT";

                        tail = CryptoTail.CreateShort(fields[i].Value.ToString());
                    }
                    break;
                case 3:
                    if (fields[i].Id == FieldType.CryptoValue && fields[i - 1].Id == FieldType.CryptoKey)
                    {
                        if (string.IsNullOrEmpty(fields[i].Value.ToString()))
                            return ErrorCodes.Mark.Serialization.NULL_OR_EMPTY_INPUT + " AT CRYPTO VALUE";

                        if (!AllowedCharacters.IsAllowed(fields[i].Value.Span))
                            return ErrorCodes.Mark.Serialization.ILLEGAL_CHARACTERS + " AT CRYPTO VALUE";

                        if (string.IsNullOrEmpty(fields[i - 1].Value.ToString()))
                            return ErrorCodes.Mark.Serialization.NULL_OR_EMPTY_INPUT + " AT CRYPTO KEY";

                        if (!AllowedCharacters.IsAllowed(fields[i - 1].Value.Span))
                            return ErrorCodes.Mark.Serialization.ILLEGAL_CHARACTERS + " AT CRYPTO KEY";

                        tail = CryptoTail.CreateFull(fields[i - 1].Value.ToString(), fields[i].Value.ToString());
                    }
                    else
                    {
                        if (!fields[i].Id.IsOptional)
                            return ErrorCodes.Mark.Serialization.INVALID_INPUT + "AT OPTIONAL";

                        if (!TryCreateOptional(fields[i], out optional))
                            return ErrorCodes.Mark.Serialization.INVALID_INPUT + "AT OPTIONAL";
                        else
                            optionalFields.Add(optional);
                    }
                    break;
                default:
                    if (!TryCreateOptional(fields[i], out optional))
                        return ErrorCodes.Mark.Serialization.INVALID_INPUT + "AT OPTIONAL";
                    else
                        optionalFields.Add(optional);
                    break;
            }
        }

        if (identifier != null && tail != null)
            return new MarkingCode(identifier, tail, optionalFields);

        return ErrorCodes.Mark.Serialization.INVALID_INPUT + "AT TAIL OR ID";
    }

    public string Serialize(MarkingCode markingCode)
    {
        StringBuilder builder = new StringBuilder();
        builder.Append(AI.GTIN);
        builder.Append(markingCode.Identifier.GTIN.AsString);
        builder.Append(AI.SERIAL);
        builder.Append(markingCode.Identifier.Serial.AsString);
        builder.Append(AI.GS);

        if (markingCode.Tail.IsShort)
        {
            builder.Append(AI.CRYPTO_SHORT);
            builder.Append(markingCode.Tail.KeyAsString);
        }
        else
        {
            builder.Append(AI.CRYPTO_KEY);
            builder.Append(markingCode.Tail.KeyAsString);
            builder.Append(AI.GS);
            builder.Append(AI.CRYPTO_VALUE);
            builder.Append(markingCode.Tail.ValueAsString);
        }

        for (int i = 0; i < markingCode.OptionalFields.Count; i++)
        {
            builder.Append(AI.GS);
            builder.Append(markingCode.OptionalFields[i].Type.Ai);
            builder.Append(markingCode.OptionalFields[i].AsString);
        }

        return builder.ToString();
    }

    private bool TryCreateOptional(Field<FieldType, char> field, out IOptionalField? optional)
    {
        switch (field.Id.Ai)
        {
            case AI.WEIGHT:
                if (Weight.TryParse(field.Value.ToString(), out Weight? weight))
                {
                    optional = weight;
                    return true;
                }
                optional = null;
                return false;
        }

        optional = null;
        return false;
    }
}

// yet one GIANT monstrosity again
/*
public class HackyUnholyStringConverter
{
    private const int GTIN_LENGTH = 14;
    private const int WEIGHT_LENGTH = 6;
    private const int LENGTH_TILL_THE_END = 1000; // also HACKY
    private readonly SequentialParser<RequiredFields, char> m_parser;

    // this is ONE BIG HACK since im using a parser not designed for this job
    // need to design a new one!
    public HackyUnholyStringConverter()
    {
        // this parser is not suitable for this type of parsing so it's HACKY
        // need to design another parser specifically for this type of optional fields and possibly with feedback on did it split
        // also possibly with errors if there are characters between the end of a field and prefix of another field
        // SO IT'S JUST A TEST VERSION!!!!
        m_parser = SequentialParser<RequiredFields, char>.Create()
            .Add(RequiredFields.GTIN, new TrimSplit<char>(new PrefixSplit<char>(AI.GTIN.AsMemory(), GTIN_LENGTH), AI.GTIN.Length, 0))
            .Add(RequiredFields.Serial, new TrimSplit<char>(new BetweenSplit<char>(AI.SERIAL.AsMemory(), AI.GS.AsMemory()), AI.SERIAL.Length, AI.GS.Length))
            // parallel fields
            // trying 91 first since it will always end with GS
            .Add(RequiredFields.CryptoKey, new TrimSplit<char>(new BetweenSplit<char>(AI.CRYPTO_KEY.AsMemory(), AI.GS.AsMemory()), AI.CRYPTO_KEY.Length, AI.GS.Length))
            // trying 92 but with GS if there's an optional field
            .Add(RequiredFields.CryptoValue, new TrimSplit<char>(new BetweenSplit<char>(AI.CRYPTO_VALUE.AsMemory(), AI.GS.AsMemory()), AI.CRYPTO_VALUE.Length, AI.GS.Length))
            // if could not find those two above then try a short version but again with GS
            .Add(RequiredFields.CryptoKeyShort, new TrimSplit<char>(new BetweenSplit<char>(AI.CRYPTO_SHORT.AsMemory(), AI.GS.AsMemory()), AI.CRYPTO_SHORT.Length, AI.GS.Length))
            // then trying to find optional fields
            .Add(RequiredFields.Weight, new TrimSplit<char>(new PrefixSplit<char>(AI.WEIGHT.AsMemory(), WEIGHT_LENGTH), AI.WEIGHT.Length, 0))
            // if did not find any of those we "presume" the pointer did not move and then trying the length capped ones
            .Add(RequiredFields.CryptoKeyShort, new TrimSplit<char>(new PrefixSplit<char>(AI.CRYPTO_SHORT.AsMemory(), LENGTH_TILL_THE_END), AI.CRYPTO_SHORT.Length, 0))
            .Add(RequiredFields.CryptoValue, new TrimSplit<char>(new PrefixSplit<char>(AI.CRYPTO_VALUE.AsMemory(), LENGTH_TILL_THE_END), AI.CRYPTO_VALUE.Length, 0))
            .Build();
    }

    // needs refactoring
    // split into different methods creating identifier and cryptotail
    // a chain of creating different elements from the same list?
    // an order restricted chain!
    public Result<MarkingCode, string> FromString(string markingCode)
    {
        MarkingCode.Builder builder = MarkingCode.Create();
        Result<GTIN, string> gtin = ErrorCodes.Mark.Serialization.GTIN_NOT_PRESENT;
        Result<SerialNumber, string> serial = ErrorCodes.Mark.Serialization.SERIAL_NUMBER_NOT_PRESENT;
        Result<CryptoTail, string> cryptoTail = ErrorCodes.Mark.Serialization.CRYPTO_TAIL_NOT_PRESENT;
        ReadOnlyMemory<char> cryptoShort = ReadOnlyMemory<char>.Empty;
        ReadOnlyMemory<char> cryptoKey = ReadOnlyMemory<char>.Empty;
        ReadOnlyMemory<char> cryptoValue = ReadOnlyMemory<char>.Empty;
        ReadOnlyMemory<char> weight = ReadOnlyMemory<char>.Empty;

        List <Field<RequiredFields, char>> fields = m_parser.Parse(markingCode.AsMemory());

        for (int i = 0; i < fields.Count; i++)
        {
            switch(fields[i].Id)
            {
                case RequiredFields.GTIN:
                    gtin = CreateGtin(fields[i].Value);
                    break;
                case RequiredFields.Serial:
                    serial = CreateSerial(fields[i].Value);
                    break;
                case RequiredFields.CryptoKey:
                    cryptoKey = fields[i].Value;
                    break;
                case RequiredFields.CryptoValue:
                    cryptoValue = fields[i].Value;
                    break;
                case RequiredFields.CryptoKeyShort:
                    cryptoShort = fields[i].Value;
                    break;
                case RequiredFields.Weight:
                    weight = fields[i].Value;
                    break;
            }
        }

        if (!cryptoKey.IsEmpty && !cryptoValue.IsEmpty)
            cryptoTail = CryptoTail.Create(cryptoKey.ToString(), cryptoValue.ToString());

        if (!cryptoShort.IsEmpty)
            cryptoTail = CryptoTail.CreateShort(cryptoShort.ToString());

        if (gtin.IsError)
            return gtin.Error;

        if (serial.IsError)
            return serial.Error;

        if (cryptoTail.IsError)
            return cryptoTail.Error;

        IdentificationCode identifier = new IdentificationCode(gtin.Value, serial.Value);
        builder.Add(identifier).Add(cryptoTail.Value);

        if (!weight.IsEmpty)
            builder.Add(new IOptionalField(RequiredFields.Weight, weight.ToString()));

        return builder.Build();
    }

    // mostly clean and beautiful
    // devide mandatory fieldType and optional fieldType
    public string ToString(MarkingCode markingCode)
    {
        StringBuilder builder = new StringBuilder();
        builder.Append(AI.GTIN);
        builder.Append(markingCode.Identifier.GTIN.AsString);
        builder.Append(AI.SERIAL);
        builder.Append(markingCode.Identifier.Serial.Value);
        builder.Append(AI.GS);

        if (markingCode.Tail.IsShort)
        {
            builder.Append(AI.CRYPTO_SHORT);
            builder.Append(markingCode.Tail.StringKey);
        }
        else
        {
            builder.Append(AI.CRYPTO_KEY);
            builder.Append(markingCode.Tail.StringKey);
            builder.Append(AI.GS);
            builder.Append(AI.CRYPTO_VALUE);
            builder.Append(markingCode.Tail.StringValue);
        }

        if (markingCode.HasOptionalFields)
        {
            for (int i = 0; i < markingCode.OptionalFields.Count; i++)
            {
                // automate matching AI to a fieldType
                // a map of fields and AI codes?
                if (markingCode.OptionalFields[i].Type == RequiredFields.Weight)
                {
                    builder.Append(AI.GS);
                    builder.Append(AI.WEIGHT);
                    builder.Append(markingCode.OptionalFields[i].Value);
                }
            }
        }

        return builder.ToString();
    }

    private Result<GTIN, string> CreateGtin(ReadOnlyMemory<char> value)
    {
        if (GTIN.TryParse(value.ToString(), out GTIN? gtin))
            return gtin;

        return ErrorCodes.Mark.Serialization.GTIN_PARSING;
    }

    private Result<SerialNumber, string> CreateSerial(ReadOnlyMemory<char> shortKey)
    {
        return SerialNumber.Create(shortKey.ToString());
    }
}
}
*/
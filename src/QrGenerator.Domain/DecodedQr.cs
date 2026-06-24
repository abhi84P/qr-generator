namespace QrGenerator.Domain;

public sealed record DecodedQr(
    string RawText,
    QrType? RecognizedType,
    IReadOnlyList<DecodedField> Fields)
{
    public static DecodedQr Raw(string text) => new(text, null, []);
}

public sealed record DecodedField(string Label, string Value);

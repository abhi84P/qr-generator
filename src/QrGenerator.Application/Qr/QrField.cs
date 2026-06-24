namespace QrGenerator.Application.Qr;

public enum QrFieldKind
{
    Text,
    MultiLine,
    Email,
    Url,
    Tel,
    Select
}

public sealed record QrField(
    string Name,
    string Label,
    QrFieldKind Kind = QrFieldKind.Text,
    bool Required = true,
    IReadOnlyList<string>? Options = null);

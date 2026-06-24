using QrGenerator.Domain;

namespace QrGenerator.Application.Qr;

public interface IQrPayloadBuilder
{
    QrType Type { get; }
    string DisplayName { get; }
    IReadOnlyList<QrField> Schema { get; }
    string Build(IReadOnlyDictionary<string, string?> values);
}

using QrGenerator.Domain;

namespace QrGenerator.Application.Qr;

public abstract class QrPayloadBuilder : IQrPayloadBuilder
{
    public abstract QrType Type { get; }
    public abstract string DisplayName { get; }
    public abstract IReadOnlyList<QrField> Schema { get; }
    public abstract string Build(IReadOnlyDictionary<string, string?> values);

    protected static string Required(IReadOnlyDictionary<string, string?> values, string name)
    {
        if (!values.TryGetValue(name, out var value) || string.IsNullOrWhiteSpace(value))
            throw new ArgumentException($"Field '{name}' is required.", name);

        return value.Trim();
    }

    protected static string? Optional(IReadOnlyDictionary<string, string?> values, string name)
        => values.TryGetValue(name, out var value) && !string.IsNullOrWhiteSpace(value)
            ? value.Trim()
            : null;
}

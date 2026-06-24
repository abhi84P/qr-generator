using QrGenerator.Domain;

namespace QrGenerator.Application.Qr;

public interface IQrPayloadBuilderRegistry
{
    IReadOnlyList<IQrPayloadBuilder> All { get; }
    IQrPayloadBuilder Resolve(QrType type);
}

public sealed class QrPayloadBuilderRegistry : IQrPayloadBuilderRegistry
{
    private readonly IReadOnlyDictionary<QrType, IQrPayloadBuilder> _byType;

    public QrPayloadBuilderRegistry(IEnumerable<IQrPayloadBuilder> builders)
    {
        All = builders.ToList();
        _byType = All.ToDictionary(builder => builder.Type);
    }

    public IReadOnlyList<IQrPayloadBuilder> All { get; }

    public IQrPayloadBuilder Resolve(QrType type)
        => _byType.TryGetValue(type, out var builder)
            ? builder
            : throw new NotSupportedException($"No payload builder registered for '{type}'.");
}

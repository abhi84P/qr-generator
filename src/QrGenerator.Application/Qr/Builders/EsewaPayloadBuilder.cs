using QrGenerator.Domain;

namespace QrGenerator.Application.Qr.Builders;

public sealed class EsewaPayloadBuilder : JsonPayloadBuilder
{
    public override QrType Type => QrType.Esewa;
    public override string DisplayName => "eSewa";

    public override IReadOnlyList<QrField> Schema =>
    [
        new("eSewa_id", "eSewa ID", QrFieldKind.Tel),
        new("name", "Name")
    ];
}

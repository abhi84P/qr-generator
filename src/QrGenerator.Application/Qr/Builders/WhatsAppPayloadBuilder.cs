using System.Text.RegularExpressions;
using QrGenerator.Domain;

namespace QrGenerator.Application.Qr.Builders;

public sealed partial class WhatsAppPayloadBuilder : QrPayloadBuilder
{
    public override QrType Type => QrType.WhatsApp;
    public override string DisplayName => "WhatsApp Link";

    public override IReadOnlyList<QrField> Schema =>
    [
        new("phone", "Phone (international, e.g. 14155552671)", QrFieldKind.Tel),
        new("message", "Prefilled Message", QrFieldKind.MultiLine, Required: false)
    ];

    public override string Build(IReadOnlyDictionary<string, string?> values)
    {
        var phone = DigitsOnly().Replace(Required(values, "phone"), "");
        if (phone.Length is < 8 or > 15)
            throw new ArgumentException("Phone must be 8-15 digits in international format.", "phone");

        var url = $"https://wa.me/{phone}";
        var message = Optional(values, "message");
        if (message is not null)
            url += $"?text={Uri.EscapeDataString(message)}";

        return url;
    }

    [GeneratedRegex("[^0-9]")]
    private static partial Regex DigitsOnly();
}

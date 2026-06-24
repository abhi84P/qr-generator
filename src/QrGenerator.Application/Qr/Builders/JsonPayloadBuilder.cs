using System.Text.Json;

namespace QrGenerator.Application.Qr.Builders;

public abstract class JsonPayloadBuilder : QrPayloadBuilder
{
    public override string Build(IReadOnlyDictionary<string, string?> values)
    {
        var payload = new Dictionary<string, string>();
        foreach (var field in Schema)
        {
            var value = field.Required ? Required(values, field.Name) : Optional(values, field.Name);
            if (value is not null)
                payload[field.Name] = value;
        }

        return JsonSerializer.Serialize(payload);
    }
}

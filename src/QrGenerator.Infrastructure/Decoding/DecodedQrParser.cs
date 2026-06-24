using System.Text.Json;
using System.Text.RegularExpressions;
using QrGenerator.Domain;

namespace QrGenerator.Infrastructure.Decoding;

public static partial class DecodedQrParser
{
    public static DecodedQr Parse(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return DecodedQr.Raw(string.Empty);

        if (text.StartsWith("BEGIN:VCARD", StringComparison.OrdinalIgnoreCase))
            return ParseVCard(text);

        if (text.Contains("wa.me/", StringComparison.OrdinalIgnoreCase))
            return ParseWhatsApp(text);

        if (text.StartsWith("Bank Account", StringComparison.OrdinalIgnoreCase))
            return ParseBank(text);

        if (text.TrimStart().StartsWith('{') && text.Contains("eSewa_id", StringComparison.OrdinalIgnoreCase))
            return ParseJson(text, QrType.Esewa, EsewaLabels);

        if (text.TrimStart().StartsWith('{') && text.Contains("accountNumber", StringComparison.OrdinalIgnoreCase))
            return ParseJson(text, QrType.BankJson, BankJsonLabels);

        return DecodedQr.Raw(text);
    }

    private static readonly (string Key, string Label)[] EsewaLabels =
    [
        ("eSewa_id", "eSewa ID"),
        ("name", "Name")
    ];

    private static readonly (string Key, string Label)[] BankJsonLabels =
    [
        ("accountNumber", "Account Number"),
        ("accountName", "Account Name"),
        ("bankCode", "Bank Code"),
        ("accountType", "Account Type")
    ];

    private static DecodedQr ParseJson(string text, QrType type, (string Key, string Label)[] labels)
    {
        try
        {
            using var document = JsonDocument.Parse(text);
            var root = document.RootElement;
            var fields = new List<DecodedField>();
            foreach (var (key, label) in labels)
                Add(fields, label, Property(root, key));

            return new DecodedQr(text, type, fields);
        }
        catch (JsonException)
        {
            return DecodedQr.Raw(text);
        }
    }

    private static string? Property(JsonElement root, string name)
        => root.TryGetProperty(name, out var value) ? value.GetString() : null;

    private static DecodedQr ParseVCard(string text)
    {
        var fields = new List<DecodedField>();
        Add(fields, "Name", Line(text, "FN"));
        Add(fields, "Email", Line(text, "EMAIL"));
        Add(fields, "Office Address", Unescape(Line(text, "ADR")?.Trim(';', ' ')));
        Add(fields, "Company Link", Line(text, "URL"));

        var note = Line(text, "NOTE");
        if (note is not null && note.StartsWith("Blood Group:", StringComparison.OrdinalIgnoreCase))
            Add(fields, "Blood Group", note["Blood Group:".Length..].Trim());

        return new DecodedQr(text, QrType.EmployeeIdentity, fields);
    }

    private static DecodedQr ParseWhatsApp(string text)
    {
        var match = WaMeRegex().Match(text);
        var fields = new List<DecodedField>();
        if (match.Success)
        {
            Add(fields, "Phone", match.Groups["num"].Value);
            var query = match.Groups["text"].Value;
            if (!string.IsNullOrEmpty(query))
                Add(fields, "Message", Uri.UnescapeDataString(query));
        }

        return new DecodedQr(text, QrType.WhatsApp, fields);
    }

    private static DecodedQr ParseBank(string text)
    {
        var fields = new List<DecodedField>();
        foreach (var line in text.Split('\n', StringSplitOptions.RemoveEmptyEntries))
        {
            var separator = line.IndexOf(':');
            if (separator <= 0)
                continue;

            Add(fields, line[..separator].Trim(), line[(separator + 1)..].Trim());
        }

        return new DecodedQr(text, QrType.BankAccount, fields);
    }

    private static void Add(List<DecodedField> fields, string label, string? value)
    {
        if (!string.IsNullOrWhiteSpace(value))
            fields.Add(new DecodedField(label, value));
    }

    private static string? Line(string text, string key)
    {
        foreach (var raw in text.Split('\n'))
        {
            var line = raw.TrimEnd('\r');
            var separator = line.IndexOf(':');
            if (separator <= 0)
                continue;

            var name = line[..separator].Split(';', 2)[0];
            if (name.Equals(key, StringComparison.OrdinalIgnoreCase))
                return line[(separator + 1)..];
        }

        return null;
    }

    private static string? Unescape(string? value)
        => value?.Replace("\\n", "\n").Replace("\\,", ",").Replace("\\;", ";").Replace("\\\\", "\\");

    [GeneratedRegex(@"wa\.me/(?<num>\d+)(?:\?text=(?<text>[^\s]*))?", RegexOptions.IgnoreCase)]
    private static partial Regex WaMeRegex();
}

using System.Text;
using QrGenerator.Domain;

namespace QrGenerator.Application.Qr.Builders;

public sealed class EmployeeIdentityPayloadBuilder : QrPayloadBuilder
{
    private static readonly string[] BloodGroups =
        ["A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-"];

    public override QrType Type => QrType.EmployeeIdentity;
    public override string DisplayName => "Employee Identity";

    public override IReadOnlyList<QrField> Schema =>
    [
        new("fullName", "Full Name"),
        new("email", "Email", QrFieldKind.Email),
        new("officeAddress", "Office Address", QrFieldKind.MultiLine),
        new("companyLink", "Company Link", QrFieldKind.Url),
        new("bloodGroup", "Blood Group", QrFieldKind.Select, Required: false, Options: BloodGroups)
    ];

    public override string Build(IReadOnlyDictionary<string, string?> values)
    {
        var name = Required(values, "fullName");
        var email = Required(values, "email");
        var address = Required(values, "officeAddress");
        var company = Optional(values, "companyLink");
        var bloodGroup = Optional(values, "bloodGroup");

        var sb = new StringBuilder();
        sb.AppendLine("BEGIN:VCARD");
        sb.AppendLine("VERSION:3.0");
        sb.AppendLine($"FN:{Escape(name)}");
        sb.AppendLine($"N:;{Escape(name)};;;");
        sb.AppendLine($"EMAIL;TYPE=WORK:{email}");
        sb.AppendLine($"ADR;TYPE=WORK:;;{Escape(address)};;;;");
        if (company is not null)
            sb.AppendLine($"URL:{company}");
        if (bloodGroup is not null)
            sb.AppendLine($"NOTE:Blood Group: {bloodGroup}");
        sb.Append("END:VCARD");

        return sb.ToString();
    }

    private static string Escape(string value)
        => value.Replace("\\", "\\\\")
                .Replace(";", "\\;")
                .Replace(",", "\\,")
                .Replace("\r\n", "\\n")
                .Replace("\n", "\\n");
}

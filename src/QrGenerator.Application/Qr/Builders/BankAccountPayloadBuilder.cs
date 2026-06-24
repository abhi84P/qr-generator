using System.Text;
using QrGenerator.Domain;

namespace QrGenerator.Application.Qr.Builders;

public sealed class BankAccountPayloadBuilder : QrPayloadBuilder
{
    public override QrType Type => QrType.BankAccount;
    public override string DisplayName => "Bank Account";

    public override IReadOnlyList<QrField> Schema =>
    [
        new("accountName", "Account Holder Name"),
        new("bankName", "Bank Name"),
        new("accountNumber", "Account Number"),
        new("branch", "Branch", Required: false)
    ];

    public override string Build(IReadOnlyDictionary<string, string?> values)
    {
        var name = Required(values, "accountName");
        var bank = Required(values, "bankName");
        var account = Required(values, "accountNumber");
        var branch = Optional(values, "branch");

        var sb = new StringBuilder();
        sb.AppendLine("Bank Account");
        sb.AppendLine($"Name: {name}");
        sb.AppendLine($"Bank: {bank}");
        sb.Append($"Account: {account}");
        if (branch is not null)
            sb.Append($"\nBranch: {branch}");

        return sb.ToString();
    }
}

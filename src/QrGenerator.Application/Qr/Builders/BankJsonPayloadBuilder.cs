using QrGenerator.Domain;

namespace QrGenerator.Application.Qr.Builders;

public sealed class BankJsonPayloadBuilder : JsonPayloadBuilder
{
    public override QrType Type => QrType.BankJson;
    public override string DisplayName => "Bank Account (QR)";

    public override IReadOnlyList<QrField> Schema =>
    [
        new("accountNumber", "Account Number"),
        new("accountName", "Account Name"),
        new("bankCode", "Bank Code"),
        new("accountType", "Account Type", Required: false)
    ];
}

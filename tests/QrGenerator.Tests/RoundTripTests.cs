using FluentAssertions;
using QrGenerator.Application.Qr.Builders;
using QrGenerator.Domain;
using QrGenerator.Infrastructure.Decoding;
using QrGenerator.Infrastructure.Encoding;

namespace QrGenerator.Tests;

public class RoundTripTests
{
    private readonly QrCoderEncoder _encoder = new();
    private readonly ZXingQrDecoder _decoder = new();

    [Fact]
    public void Employee_EncodeThenDecode_RecoversFields()
    {
        var payload = new EmployeeIdentityPayloadBuilder().Build(new Dictionary<string, string?>
        {
            ["fullName"] = "John Smith",
            ["email"] = "john@corp.com",
            ["officeAddress"] = "1 Main St",
            ["companyLink"] = "https://corp.com",
            ["bloodGroup"] = "O+"
        });

        var decoded = RoundTrip(payload);

        decoded.RecognizedType.Should().Be(QrType.EmployeeIdentity);
        decoded.Fields.Should().Contain(f => f.Label == "Name" && f.Value == "John Smith");
        decoded.Fields.Should().Contain(f => f.Label == "Email" && f.Value == "john@corp.com");
        decoded.Fields.Should().Contain(f => f.Label == "Blood Group" && f.Value == "O+");
    }

    [Fact]
    public void WhatsApp_EncodeThenDecode_RecoversPhoneAndMessage()
    {
        var payload = new WhatsAppPayloadBuilder().Build(new Dictionary<string, string?>
        {
            ["phone"] = "14155552671",
            ["message"] = "hi there"
        });

        var decoded = RoundTrip(payload);

        decoded.RecognizedType.Should().Be(QrType.WhatsApp);
        decoded.Fields.Should().Contain(f => f.Label == "Phone" && f.Value == "14155552671");
        decoded.Fields.Should().Contain(f => f.Label == "Message" && f.Value == "hi there");
    }

    [Fact]
    public void Bank_EncodeThenDecode_RecoversFields()
    {
        var payload = new BankAccountPayloadBuilder().Build(new Dictionary<string, string?>
        {
            ["accountName"] = "Jane Doe",
            ["bankName"] = "Acme Bank",
            ["accountNumber"] = "12345678"
        });

        var decoded = RoundTrip(payload);

        decoded.RecognizedType.Should().Be(QrType.BankAccount);
        decoded.Fields.Should().Contain(f => f.Label == "Name" && f.Value == "Jane Doe");
        decoded.Fields.Should().Contain(f => f.Label == "Account" && f.Value == "12345678");
    }

    [Fact]
    public void Esewa_EncodeThenDecode_RecoversFields()
    {
        var payload = new EsewaPayloadBuilder().Build(new Dictionary<string, string?>
        {
            ["eSewa_id"] = "9800000000",
            ["name"] = "Test User"
        });

        var decoded = RoundTrip(payload);

        decoded.RecognizedType.Should().Be(QrType.Esewa);
        decoded.Fields.Should().Contain(f => f.Label == "eSewa ID" && f.Value == "9800000000");
        decoded.Fields.Should().Contain(f => f.Label == "Name" && f.Value == "Test User");
    }

    [Fact]
    public void BankJson_EncodeThenDecode_RecoversFields()
    {
        var payload = new BankJsonPayloadBuilder().Build(new Dictionary<string, string?>
        {
            ["accountNumber"] = "12345678901",
            ["accountName"] = "TEST USER",
            ["bankCode"] = "TESTNPKA",
            ["accountType"] = "SAVINGS ACCOUNT"
        });

        var decoded = RoundTrip(payload);

        decoded.RecognizedType.Should().Be(QrType.BankJson);
        decoded.Fields.Should().Contain(f => f.Label == "Account Number" && f.Value == "12345678901");
        decoded.Fields.Should().Contain(f => f.Label == "Bank Code" && f.Value == "TESTNPKA");
        decoded.Fields.Should().Contain(f => f.Label == "Account Type" && f.Value == "SAVINGS ACCOUNT");
    }

    private DecodedQr RoundTrip(string payload)
    {
        var png = _encoder.EncodePng(payload);
        using var stream = new MemoryStream(png);
        return _decoder.Decode(stream);
    }
}

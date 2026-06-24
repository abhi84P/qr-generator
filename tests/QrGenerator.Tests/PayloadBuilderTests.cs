using FluentAssertions;
using QrGenerator.Application.Qr.Builders;

namespace QrGenerator.Tests;

public class PayloadBuilderTests
{
    [Fact]
    public void BankAccount_BuildsLabeledPayload()
    {
        var builder = new BankAccountPayloadBuilder();
        var payload = builder.Build(new Dictionary<string, string?>
        {
            ["accountName"] = "Jane Doe",
            ["bankName"] = "Acme Bank",
            ["accountNumber"] = "12345678"
        });

        payload.Should().Contain("Name: Jane Doe");
        payload.Should().Contain("Bank: Acme Bank");
        payload.Should().Contain("Account: 12345678");
    }

    [Fact]
    public void BankAccount_MissingRequiredField_Throws()
    {
        var builder = new BankAccountPayloadBuilder();
        var act = () => builder.Build(new Dictionary<string, string?> { ["accountName"] = "Jane" });

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Employee_BuildsVCard()
    {
        var builder = new EmployeeIdentityPayloadBuilder();
        var payload = builder.Build(new Dictionary<string, string?>
        {
            ["fullName"] = "John Smith",
            ["email"] = "john@corp.com",
            ["officeAddress"] = "1 Main St",
            ["bloodGroup"] = "O+"
        });

        payload.Should().StartWith("BEGIN:VCARD");
        payload.Should().Contain("FN:John Smith");
        payload.Should().Contain("Blood Group: O+");
        payload.Should().EndWith("END:VCARD");
    }

    [Theory]
    [InlineData("14155552671", "https://wa.me/14155552671")]
    [InlineData("+1 (415) 555-2671", "https://wa.me/14155552671")]
    public void WhatsApp_NormalizesPhone(string input, string expected)
    {
        var builder = new WhatsAppPayloadBuilder();
        var payload = builder.Build(new Dictionary<string, string?> { ["phone"] = input });

        payload.Should().Be(expected);
    }

    [Fact]
    public void WhatsApp_AppendsEncodedMessage()
    {
        var builder = new WhatsAppPayloadBuilder();
        var payload = builder.Build(new Dictionary<string, string?>
        {
            ["phone"] = "14155552671",
            ["message"] = "hi there"
        });

        payload.Should().Be("https://wa.me/14155552671?text=hi%20there");
    }

    [Fact]
    public void WhatsApp_TooShortPhone_Throws()
    {
        var builder = new WhatsAppPayloadBuilder();
        var act = () => builder.Build(new Dictionary<string, string?> { ["phone"] = "123" });

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Esewa_BuildsExpectedJson()
    {
        var builder = new EsewaPayloadBuilder();
        var payload = builder.Build(new Dictionary<string, string?>
        {
            ["eSewa_id"] = "9800000000",
            ["name"] = "Test User"
        });

        payload.Should().Be("{\"eSewa_id\":\"9800000000\",\"name\":\"Test User\"}");
    }

    [Fact]
    public void BankJson_BuildsExpectedJson()
    {
        var builder = new BankJsonPayloadBuilder();
        var payload = builder.Build(new Dictionary<string, string?>
        {
            ["accountNumber"] = "12345678901",
            ["accountName"] = "TEST USER",
            ["bankCode"] = "TESTNPKA",
            ["accountType"] = "SAVINGS ACCOUNT"
        });

        payload.Should().Be(
            "{\"accountNumber\":\"12345678901\",\"accountName\":\"TEST USER\"," +
            "\"bankCode\":\"TESTNPKA\",\"accountType\":\"SAVINGS ACCOUNT\"}");
    }

    [Fact]
    public void BankJson_OmitsOptionalWhenMissing()
    {
        var builder = new BankJsonPayloadBuilder();
        var payload = builder.Build(new Dictionary<string, string?>
        {
            ["accountNumber"] = "12345678901",
            ["accountName"] = "TEST USER",
            ["bankCode"] = "TESTNPKA"
        });

        payload.Should().NotContain("accountType");
    }
}

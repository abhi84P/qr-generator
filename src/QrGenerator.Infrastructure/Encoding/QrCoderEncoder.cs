using QRCoder;
using QrGenerator.Application.Abstractions;

namespace QrGenerator.Infrastructure.Encoding;

public sealed class QrCoderEncoder : IQrEncoder
{
    public byte[] EncodePng(string payload, int pixelsPerModule = 20)
    {
        if (string.IsNullOrWhiteSpace(payload))
            throw new ArgumentException("Payload must not be empty.", nameof(payload));

        using var generator = new QRCodeGenerator();
        using var data = generator.CreateQrCode(payload, QRCodeGenerator.ECCLevel.Q);
        var png = new PngByteQRCode(data);
        return png.GetGraphic(pixelsPerModule);
    }
}

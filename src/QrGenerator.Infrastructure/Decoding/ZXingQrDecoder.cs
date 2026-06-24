using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using ZXing;
using ZXing.Common;
using QrGenerator.Application.Abstractions;
using QrGenerator.Domain;

namespace QrGenerator.Infrastructure.Decoding;

public sealed class ZXingQrDecoder : IQrDecoder
{
    private static readonly BarcodeReaderGeneric Reader = new()
    {
        AutoRotate = true,
        Options = new DecodingOptions
        {
            TryHarder = true,
            PossibleFormats = [BarcodeFormat.QR_CODE]
        }
    };

    public DecodedQr Decode(Stream imageStream)
    {
        using var image = Image.Load<Rgb24>(imageStream);

        var pixels = new byte[image.Width * image.Height * 3];
        image.CopyPixelDataTo(pixels);

        var source = new RGBLuminanceSource(pixels, image.Width, image.Height, RGBLuminanceSource.BitmapFormat.RGB24);
        var result = Reader.Decode(source);
        if (result is null)
            throw new InvalidOperationException("No QR code found in the image.");

        return DecodedQrParser.Parse(result.Text);
    }
}

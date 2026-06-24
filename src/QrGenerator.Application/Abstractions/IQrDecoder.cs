using QrGenerator.Domain;

namespace QrGenerator.Application.Abstractions;

public interface IQrDecoder
{
    DecodedQr Decode(Stream imageStream);
}

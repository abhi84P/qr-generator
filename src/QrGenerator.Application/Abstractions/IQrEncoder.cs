namespace QrGenerator.Application.Abstractions;

public interface IQrEncoder
{
    byte[] EncodePng(string payload, int pixelsPerModule = 20);
}

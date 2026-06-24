using QrGenerator.Domain;

namespace QrGenerator.Application.Abstractions;

public enum ExportFormat
{
    Pdf,
    Word
}

public sealed record ExportResult(byte[] Content, string ContentType, string FileName);

public interface IDocumentExporter
{
    ExportFormat Format { get; }
    ExportResult Export(DecodedQr decoded);
}

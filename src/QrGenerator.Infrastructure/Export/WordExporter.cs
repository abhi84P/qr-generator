using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using QrGenerator.Application.Abstractions;
using QrGenerator.Domain;

namespace QrGenerator.Infrastructure.Export;

public sealed class WordExporter : IDocumentExporter
{
    private const string ContentType =
        "application/vnd.openxmlformats-officedocument.wordprocessingml.document";

    public ExportFormat Format => ExportFormat.Word;

    public ExportResult Export(DecodedQr decoded)
    {
        using var stream = new MemoryStream();
        using (var document = WordprocessingDocument.Create(stream, WordprocessingDocumentType.Document))
        {
            var mainPart = document.AddMainDocumentPart();
            mainPart.Document = new Document();
            var content = mainPart.Document.AppendChild(new Body());

            content.AppendChild(Heading("Decoded QR Code"));

            if (decoded.Fields.Count == 0)
            {
                content.AppendChild(Paragraph(decoded.RawText));
            }
            else
            {
                foreach (var field in decoded.Fields)
                    content.AppendChild(FieldParagraph(field.Label, field.Value));
            }
        }

        return new ExportResult(stream.ToArray(), ContentType, "decoded-qr.docx");
    }

    private static Paragraph Heading(string text)
    {
        var run = new Run(new Text(text));
        run.RunProperties = new RunProperties(new Bold(), new FontSize { Val = "40" });
        return new Paragraph(run);
    }

    private static Paragraph FieldParagraph(string label, string value)
    {
        var labelRun = new Run(new Text($"{label}: ") { Space = SpaceProcessingModeValues.Preserve });
        labelRun.RunProperties = new RunProperties(new Bold());
        return new Paragraph(labelRun, new Run(new Text(value)));
    }

    private static Paragraph Paragraph(string text) => new(new Run(new Text(text)));
}

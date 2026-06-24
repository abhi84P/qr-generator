using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using QrGenerator.Application.Abstractions;
using QrGenerator.Domain;

namespace QrGenerator.Infrastructure.Export;

public sealed class PdfExporter : IDocumentExporter
{
    public ExportFormat Format => ExportFormat.Pdf;

    public ExportResult Export(DecodedQr decoded)
    {
        var bytes = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Margin(40);
                page.Size(PageSizes.A4);
                page.DefaultTextStyle(style => style.FontSize(12));

                page.Header().Text("Decoded QR Code").FontSize(20).Bold();

                page.Content().PaddingVertical(15).Column(column =>
                {
                    column.Spacing(8);

                    if (decoded.Fields.Count == 0)
                    {
                        column.Item().Text(decoded.RawText);
                        return;
                    }

                    foreach (var field in decoded.Fields)
                    {
                        column.Item().Row(row =>
                        {
                            row.ConstantItem(160).Text(field.Label).SemiBold();
                            row.RelativeItem().Text(field.Value);
                        });
                    }
                });

                page.Footer().AlignRight().Text(text =>
                {
                    text.Span("Generated ");
                    text.Span(DateTime.UtcNow.ToString("u"));
                });
            });
        }).GeneratePdf();

        return new ExportResult(bytes, "application/pdf", "decoded-qr.pdf");
    }
}

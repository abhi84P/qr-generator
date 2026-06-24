using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using QuestPDF.Infrastructure;
using QrGenerator.Application.Abstractions;
using QrGenerator.Infrastructure.Decoding;
using QrGenerator.Infrastructure.Email;
using QrGenerator.Infrastructure.Encoding;
using QrGenerator.Infrastructure.Export;

namespace QrGenerator.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddQrInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        services.AddSingleton<IQrEncoder, QrCoderEncoder>();
        services.AddSingleton<IQrDecoder, ZXingQrDecoder>();

        services.AddSingleton<IDocumentExporter, PdfExporter>();
        services.AddSingleton<IDocumentExporter, WordExporter>();

        services.Configure<SmtpOptions>(configuration.GetSection(SmtpOptions.SectionName));
        services.AddSingleton<IEmailSender, MailKitEmailSender>();

        return services;
    }
}

using Microsoft.Extensions.DependencyInjection;
using QrGenerator.Application.Qr;
using QrGenerator.Application.Qr.Builders;

namespace QrGenerator.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddQrApplication(this IServiceCollection services)
    {
        services.AddSingleton<IQrPayloadBuilder, BankAccountPayloadBuilder>();
        services.AddSingleton<IQrPayloadBuilder, EmployeeIdentityPayloadBuilder>();
        services.AddSingleton<IQrPayloadBuilder, WhatsAppPayloadBuilder>();
        services.AddSingleton<IQrPayloadBuilder, EsewaPayloadBuilder>();
        services.AddSingleton<IQrPayloadBuilder, BankJsonPayloadBuilder>();
        services.AddSingleton<IQrPayloadBuilderRegistry, QrPayloadBuilderRegistry>();

        return services;
    }
}

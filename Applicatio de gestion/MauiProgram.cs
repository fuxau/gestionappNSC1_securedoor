using Microsoft.Extensions.Logging;
using Applicatio_de_gestion.Interfaces;
using Applicatio_de_gestion.Services;
using Applicatio_de_gestion.ViewModels;

namespace Applicatio_de_gestion;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // Configuration de HttpClient et ApiService
        builder.Services.AddHttpClient<IApiService, ApiService>(client =>
            {
                // Timeout plus long pour les connexions lentes
                client.Timeout = TimeSpan.FromSeconds(30);
            })
            .ConfigurePrimaryHttpMessageHandler(() =>
            {
                var handler = new HttpClientHandler
                {
                    // Forcer TLS 1.2
                    SslProtocols = System.Security.Authentication.SslProtocols.Tls12,
                    // Accepter tous les certificats en DEBUG
                    ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
                };
                
                System.Diagnostics.Debug.WriteLine($"[MauiProgram] HttpClientHandler configuré avec TLS 1.2");
                
                return handler;
            });
        
        // Enregistrement des services
        builder.Services.AddSingleton<PersonneService>();
        builder.Services.AddSingleton<IMqttService, MqttService>();
        builder.Services.AddSingleton<IRfidService, RfidService>();
        
        // Enregistrement des ViewModels
        builder.Services.AddTransient<MainViewModel>();
        builder.Services.AddTransient<UsersViewModel>();
        builder.Services.AddTransient<CardsViewModel>();
        builder.Services.AddTransient<DoorsViewModel>();
        builder.Services.AddTransient<MqttTestViewModel>();
        
        // Enregistrement des Pages
        builder.Services.AddTransient<MainPage>();
        builder.Services.AddTransient<Views.UsersPage>();
        builder.Services.AddTransient<Views.CardsPage>();
        builder.Services.AddTransient<Views.DoorsPage>();
        builder.Services.AddTransient<Views.MqttTestPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
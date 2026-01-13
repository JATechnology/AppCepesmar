using Microsoft.Extensions.Logging;
using PlantillaDesktopAppAndroidIOS.Service;
using Microsoft.Extensions.DependencyInjection; // Define IServiceCollection
using System.Net.Http;                         // Define AddHttpClient (extensión)
using System.Diagnostics;
using CommunityToolkit.Maui; // Necesario para Debugger.IsAttached
// ... otros usings ...

namespace PlantillaDesktopAppAndroidIOS
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            builder.Services.AddHttpClient<WebServices>(client => // <-- Corregido
            {
                // Lógica de la URL base para Android/iOS/Windows
                string baseAddress = DeviceInfo.Platform == DevicePlatform.Android ?
                    "https://10.0.2.2:44344" : "https://localhost:44344";

                client.BaseAddress = new Uri(baseAddress);
            })
        .ConfigurePrimaryHttpMessageHandler(() =>
        {
            // Manejo de certificados SSL para Android
            if (DeviceInfo.Platform == DevicePlatform.Android && Debugger.IsAttached)
            {
                return new HttpClientHandler
                {
                    // Ignorar errores de validación de certificados
                    ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
                };
            }

            // Devolver el manejador estándar para Windows, iOS, y Android en Release
            return new HttpClientHandler();
        });

            // Asegúrate de registrar también tus ViewModels:
             builder.Services.AddTransient<Pages.MainPage>();
             builder.Services.AddTransient<Pages.MenuPrincipal>();
             builder.Services.AddTransient<Pages.Registro>();
             builder.Services.AddTransient<Pages.Restore>();
             builder.Services.AddTransient<Pages.AccionesSignUp.BirthdayView>();
             builder.Services.AddTransient<Pages.AccionesSignUp.PassView>();
             builder.Services.AddTransient<Pages.AccionesSignUp.SingUp>();
             builder.Services.AddTransient<Pages.AccionesSignUp.TermsPage>();
             builder.Services.AddTransient<Pages.AccionesSignUp.VerificationPage>();
             builder.Services.AddTransient<Pages.AccionesSignUp.RegistrationSuccessPage>();

             builder.Services.AddTransient<Pages.Funcionalidad.SubAcciones>();



            return builder.Build();
        }
    }



}

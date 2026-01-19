using CommunityToolkit.Maui; // Necesario para Debugger.IsAttached
using Microsoft.Extensions.DependencyInjection; // Define IServiceCollection
using Microsoft.Extensions.Logging;
using PlantillaDesktopAppAndroidIOS.Service;
using System.Diagnostics;
using System.Net.Http;                         // Define AddHttpClient (extensión)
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
            // Configuración de logging para depuración en Debug
#if DEBUG
            builder.Logging.AddDebug();
#endif

            // Configuración de HttpClient con manejo de certificados SSL
            builder.Services.AddHttpClient<WebServices>(client => //
            {
                // Lógica de la URL base para Android/iOS/Windows
                string baseAddress = DeviceInfo.Platform == DevicePlatform.Android ?
                    "https://10.0.2.2:44344" : "https://localhost:44344";

                // Establecer la dirección base del cliente HTTP
                client.BaseAddress = new Uri(baseAddress);
            })
        .ConfigurePrimaryHttpMessageHandler(() =>
        {
            // Manejo de certificados SSL para Android
            if (DeviceInfo.Platform == DevicePlatform.Android && Debugger.IsAttached)
            {
                // Devolver un manejador que ignora errores de certificados en Debug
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
            //*Acciones Registro Signup *//
             builder.Services.AddTransient<Pages.AccionesSignUp.BirthdayView>();
             builder.Services.AddTransient<Pages.AccionesSignUp.PassView>();
            builder.Services.AddTransient<Pages.AccionesSignUp.RegistrationSuccessPage>();
            builder.Services.AddTransient<Pages.AccionesSignUp.SingUp>();
             builder.Services.AddTransient<Pages.AccionesSignUp.TermsPage>();
             builder.Services.AddTransient<Pages.AccionesSignUp.VerificationPage>();

            //*Acciones Restore *//

            builder.Services.AddTransient<Pages.AccionesResto.ResetPasswordPage>();
            builder.Services.AddTransient<Pages.AccionesResto.SuccessPage>();

            //*Acciones Espera *//
            builder.Services.AddTransient<Pages.Espera.LoadingPage>();

            //*Acciones Funcionalidad *//
            builder.Services.AddTransient<Pages.Funcionalidad.SubAcciones>();


            //*Acciones Menu *//
            builder.Services.AddTransient<Pages.Menus.BotonCatalogo>();
            builder.Services.AddTransient<Pages.Menus.MenuInferior>();

            // Registrar el servicio como Singleton (una sola instancia para toda la app)
            string dbPath = Path.Combine(FileSystem.AppDataDirectory, "mariscos.db3");
            builder.Services.AddSingleton(new CategoriaService(dbPath));

            // Registrar las páginas
            builder.Services.AddTransient<Pages.Espera.LoadingPage>();
            builder.Services.AddTransient<Pages.MainPage>(); 



            return builder.Build();
        }
    }



}

using Microsoft.Maui.Controls.PlatformConfiguration.AndroidSpecific.AppCompat;
using PlantillaDesktopAppAndroidIOS.Classes;
using PlantillaDesktopAppAndroidIOS.Pages;
using Microsoft.Maui.Controls; // Esta es la importante
using Application = Microsoft.Maui.Controls.Application;
using PlantillaDesktopAppAndroidIOS.Service;
using NavigationPage = Microsoft.Maui.Controls.NavigationPage;


namespace PlantillaDesktopAppAndroidIOS
{
    public partial class App : Application
    {

        private static BannerService _bannerService;
        public static BannerService BannerService =>
            _bannerService ??= new BannerService(Path.Combine(FileSystem.AppDataDirectory, "mariscos.db3"));

        // Servicio de Categorías (Añadido)
        private static CategoriaService _categoriaService;
        public static CategoriaService CategoriaService =>
            _categoriaService ??= new CategoriaService(Path.Combine(FileSystem.AppDataDirectory, "mariscos.db3"));

        // Servicio de Notificaciones (Añadido)
        private static NotificationService _notificationService;
        public static NotificationService NotificationService =>
            _notificationService ??= new NotificationService(Path.Combine(FileSystem.AppDataDirectory, "mariscos.db3"));
       
        public App()
        {
            InitializeComponent();


            string dbPath = Path.Combine(FileSystem.AppDataDirectory, "Cepesimages.db3");

            

        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            Task<Page> initialPageTask = InitializeApp();

            // Pantalla de carga (Splash)
            Page loadingPage = new ContentPage
            {
                Content = new VerticalStackLayout
                {
                    VerticalOptions = LayoutOptions.Center,
                    Children = {
                    new ActivityIndicator { IsRunning = true, Color = Colors.Purple },
                    new Label { Text = "Verificando sesión...", HorizontalTextAlignment = TextAlignment.Center }
                }
                }
            };

            Window window = new Window(loadingPage);

            initialPageTask.ContinueWith(t =>
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    window.Page = t.Result;
                });
            });

            return window;
        }

        private async Task<Page> InitializeApp()
        {
            // Como la clase es estática, la llamas directamente por su nombre:
            bool isLoggedIn = await AuthService.IsLoggedInAsync();

            var shell = new AppShell();

            if (!isLoggedIn)
            {
                // Si no hay sesión, mandamos a la vista pública de registro
                await MainThread.InvokeOnMainThreadAsync(async () =>
                {
                    await shell.GoToAsync("///MainPage");
                });
            }

            return shell;
        }
    }
}


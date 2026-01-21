using Microsoft.Maui.Controls; // Esta es la importante
using Microsoft.Maui.Controls.PlatformConfiguration.AndroidSpecific.AppCompat;
using PlantillaDesktopAppAndroidIOS.Classes;
using PlantillaDesktopAppAndroidIOS.Pages;
using PlantillaDesktopAppAndroidIOS.Service;
using static PlantillaDesktopAppAndroidIOS.Data.DataController;
using Application = Microsoft.Maui.Controls.Application;
using NavigationPage = Microsoft.Maui.Controls.NavigationPage;


namespace PlantillaDesktopAppAndroidIOS
{
    public partial class App : Application
    {
        //Relacion con la clase de bannerservice
        private static BannerService _bannerService;
        // Propiedad pública para acceder al servicio de banners desde una db local
        public static BannerService BannerService =>
            _bannerService ??= new BannerService(Path.Combine(FileSystem.AppDataDirectory, "mariscos.db3"));

        
        // Servicio de Categorías (Añadido)
        private static CategoriaService _categoriaService;

        // Propiedad pública para acceder al servicio de categorías desde una db local
        public static CategoriaService CategoriaService =>
            _categoriaService ??= new CategoriaService(Path.Combine(FileSystem.AppDataDirectory, "mariscos.db3"));

        // Servicio de Notificaciones (Añadido)
        private static NotificationService _notificationService;
        // Propiedad pública para acceder al servicio de notificaciones desde una db local
        public static NotificationService NotificationService =>
            _notificationService ??= new NotificationService(Path.Combine(FileSystem.AppDataDirectory, "mariscos.db3"));


        // Propiedad global para el registro en curso
        public static InfoUsuarioModel RegistroActual { get; set; } = new InfoUsuarioModel();


        public App()
        {
            InitializeComponent();

            // Ruta de la base de datos local
            string dbPath = Path.Combine(FileSystem.AppDataDirectory, "Cepesimages.db3");

            

        }
        // Método para crear la ventana principal con lógica de autenticación
        protected override Window CreateWindow(IActivationState? activationState)
        {
            // Tarea para inicializar la aplicación y verificar la sesión
            Task<Page> initialPageTask = InitializeApp();

            // Pantalla de carga (Splash)
            Page loadingPage = new ContentPage
            {
                // Diseño simple con ActivityIndicator y mensaje
                Content = new VerticalStackLayout
                {
                    VerticalOptions = LayoutOptions.Center,
                    Children = {
                    new ActivityIndicator { IsRunning = true, Color = Colors.Purple },
                    new Label { Text = "Verificando sesión...", HorizontalTextAlignment = TextAlignment.Center }
                }
                }
            };
            // Crear la ventana con la página de carga inicialmente
            Window window = new Window(loadingPage);
            // Cuando la tarea de inicialización termine, actualizar la página principal
            initialPageTask.ContinueWith(t =>
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    window.Page = t.Result;
                });
            });
            // Devolver la ventana creada
            return window;
        }
        // Método para inicializar la aplicación y verificar la sesión
        private async Task<Page> InitializeApp()
        {
            // Como la clase es estática, la llamas directamente por su nombre:
            bool isLoggedIn = await AuthService.IsLoggedInAsync();
            // Crear la instancia de AppShell
            var shell = new AppShell();
            // Verificar si el usuario está autenticado
            if (!isLoggedIn)
            {
                // Si no hay sesión, mandamos a la vista pública de registro
                await MainThread.InvokeOnMainThreadAsync(async () =>
                {
                    // Navegar a la página de inicio de sesión
                    await shell.GoToAsync("///MainPage");
                });
            }
            // Retornar la shell de la aplicación
            return shell;
        }
    }
}


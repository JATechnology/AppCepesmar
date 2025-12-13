using Microsoft.Maui.Controls.PlatformConfiguration.AndroidSpecific.AppCompat;
using PlantillaDesktopAppAndroidIOS.Classes;
using PlantillaDesktopAppAndroidIOS.Pages;
using Microsoft.Maui.Controls; // Esta es la importante
using Application = Microsoft.Maui.Controls.Application;
using NavigationPage = Microsoft.Maui.Controls.NavigationPage;


namespace PlantillaDesktopAppAndroidIOS
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();



          /*  MainPage = new ContentPage
            {
                Content = new ActivityIndicator
                {
                    IsRunning = true,
                    HorizontalOptions = LayoutOptions.Center,
                    VerticalOptions = LayoutOptions.Center
                }
            };
            // 2. Iniciar la lógica de decisión de sesión de forma asíncrona
            Task.Run(InitializeApp);*/

            /*
                        if (SessionService.IsLoggedIn())
                        {
                            // La sesión está activa: CARGAR el Shell completo (con Toolbars, Flyout, etc.)
                            // MainPage = new MenuPrincipal();
                            App.Current.MainPage = new NavigationPage(new MenuPrincipal());
                            //ShellContent..Current.GoToAsync("MenuPrincipal" + nameof(MenuPrincipal));
                        }
                        else
                        {
                            // Sesión inactiva: Cargar solo la vista de Login.
                            MainPage = new MainPage();
                            //Shell.Current.GoToAsync("MainPage");
                        }
                    }
                   */

        }


        // 💡 ANULACIÓN DE CREATEWINDOW
        protected override Window CreateWindow(IActivationState activationState)
        {
            // 1. Llamamos a InitializeApp. Esto devuelve inmediatamente un objeto Task<Page>.
            Task<Page> initialPageTask = InitializeApp();

            // 2. Creamos una página temporal (Splash Screen) mientras esperamos.
            // Esto se hace solo para asegurar que la ventana tenga contenido inicial inmediatamente.
            Page loadingPage = new ContentPage
            {
                Title = "Cargando...",
                Content = new ActivityIndicator
                {
                    IsRunning = true,
                    HorizontalOptions = LayoutOptions.Center,
                    VerticalOptions = LayoutOptions.Center
                }
            };

            // 3. Creamos la ventana con la página de carga TEMPORAL.
            Window window = new Window(loadingPage);

            // 4. Asignamos un evento para actualizar el contenido de la ventana
            // tan pronto como la tarea asíncrona termine.
            initialPageTask.ContinueWith(t =>
            {
                // Asegurarse de que el cambio a la UI se haga en el hilo principal
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    // Reemplazamos la página de carga con la página final (AppShell o LoginPage).
                    Application.Current.MainPage = t.Result;
                });
            }, TaskScheduler.Default); // Ejecutar la continuación en un hilo de fondo

            // 5. Devolver la ventana (que contiene la página de carga temporal).
            return window;
        }



        // Este método asíncrono determina qué página cargar y la devuelve.
        private async Task<Page> InitializeApp()
        {
            //Verificación de usuario Logueado
            bool isLoggedIn = await AuthService.IsLoggedInAsync();

            if (isLoggedIn)
            {
                // Sesión activa: Cargar el Shell/Page (interfaz completa).
                return  new NavigationPage(new MenuPrincipal());
                }
                else
                {
                    // Sesión inactiva: Cargar la página de Login.
                    return new NavigationPage(new MainPage());
                }
            }

        }
    }


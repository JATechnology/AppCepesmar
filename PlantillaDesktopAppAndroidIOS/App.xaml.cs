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


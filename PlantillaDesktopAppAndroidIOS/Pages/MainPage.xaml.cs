using Microsoft.Maui.Controls;
using PlantillaDesktopAppAndroidIOS.Classes;
using PlantillaDesktopAppAndroidIOS.Data;
using PlantillaDesktopAppAndroidIOS.Service;
using System.Text;
using System.Text.Json;


namespace PlantillaDesktopAppAndroidIOS.Pages
{
    public partial class MainPage : ContentPage
    {
        readonly PressRepository service = new PressRepository();
        private readonly CategoriaService _categoriaService;
        public MainPage(CategoriaService service)
        {
            InitializeComponent();

            Title = "";
            _categoriaService = service;
        }

        private async void ButtonLogin_Clicked(object sender, EventArgs e)
        {

            try
            {

                /*Pruebas */

                
          
            string usuario=UsernameEntry.Text;
            string pass = PasswordEntry.Text;


                usuario = "leorodriguez";
                pass = "Pruebita";

            string response = JsonSerializer.Serialize(service.Getosd(usuario, pass));



            // 3. Crear el contenido de la solicitud
            var content = new StringContent(
                response,
                Encoding.UTF8,
                "application/json" // Indicar que el contenido es JSON
            );
           

            if (response.Contains("Bienvenido"))
            {

                string fakeToken = Guid.NewGuid().ToString();
                string userId = "1001";

                // 1. Guardar la sesión y datos en SecureStorage
                await AuthService.LoginAsync(fakeToken, userId, usuario);

                await DisplayAlertAsync("Éxito", $"Bienvenido, {usuario}.", "OK");

                // 2. Navegar a la interfaz principal (AppShell)

          
                    MainThread.BeginInvokeOnMainThread(async () =>
                    {
                      
                        // Esto reinicia el stack y carga el AppShell como raíz
                        Application.Current.MainPage = new AppShell();

                        // Una vez reiniciado, navegas a la ruta registrada si no es la página de inicio por defecto
                        await Shell.Current.GoToAsync("//MenuPrincipal");
                        
                    });
                }
            else
            {
                await DisplayAlertAsync("Error", "Credenciales inválidas.", "OK");
            }

            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Error", $"Ocurrió un error: {ex.Message}", "OK");
                return;
            }


        }

        private async void OnForgotPasswordTapped(object sender, TappedEventArgs e)
        {
            DisplayAlertAsync( "Recuperar Contraseña", "Se ha iniciado el proceso de recuperación de contraseña.", "OK");
            // Aquí deberías implementar la lógica para la recuperación de contraseña.


           // MainThread.BeginInvokeOnMainThread(() => Application.Current.MainPage = new Restore());

            MainThread.BeginInvokeOnMainThread(async () =>
            {
                // Esperamos un momento a que el Shell esté listo en pantalla
                await Task.Delay(100);
                await Shell.Current.GoToAsync("//Recupera");
            });

        }



        private async void ButtonRegistrarme_Clicked(object sender, EventArgs e)
        {
    
            DisplayAlertAsync( "Proporcionanos tu ubicación", "Para seguir el proceso de registro sera necesario proporcionar tu ubicación", "OK");
            // Aquí deberías implementar la lógica para la recuperación de contraseña.

            
            MainThread.BeginInvokeOnMainThread(async () => 
        {
            // Esperamos un momento a que el Shell esté listo en pantalla
            await Task.Delay(100); 
            await Shell.Current.GoToAsync("//Ubicacion"); 
        });
            // MainThread.BeginInvokeOnMainThread(() => Application.Current.MainPage = new Registro());

        }

      
    }
}

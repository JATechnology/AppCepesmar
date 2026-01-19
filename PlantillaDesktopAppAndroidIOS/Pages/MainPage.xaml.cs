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
        // Servicio web de obtencion de elementos de API
        readonly PressRepository service = new PressRepository();
        // Servicio de Categorías
        private readonly CategoriaService _categoriaService;
        public MainPage(CategoriaService service)
        {
            InitializeComponent();

            Title = "";
            // 3. Asignamos el valor. Aquí es donde deja de ser NULL por la inyección de dependencias
            _categoriaService = service;
        }

        // Método para acciones del botón de login
        private async void ButtonLogin_Clicked(object sender, EventArgs e)
        {

            try
            {
                // 2. Obtener los datos ingresados por el usuario
                string usuario =UsernameEntry.Text;
            string pass = PasswordEntry.Text;

                /*Pruebas */
                usuario = "leorodriguez";
                pass = "Pruebita";

                // Serializar los datos a JSON
                string response = JsonSerializer.Serialize(service.Getosd(usuario, pass));



            // 3. Crear el contenido de la solicitud
            var content = new StringContent(
                response,
                Encoding.UTF8,
                "application/json" // Indicar que el contenido es JSON
            );

                // Simular Validacion de respuesta de API
                if (response.Contains("Bienvenido"))
            {
                    // Simular token y userId
                    string fakeToken = Guid.NewGuid().ToString();
                    // Simular userId
                    string userId = "1001";

                // 1. Guardar la sesión y datos en SecureStorage
                await AuthService.LoginAsync(fakeToken, userId, usuario);
                    // Mostrar mensaje de bienvenida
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
                    // Mostrar mensaje de error
                    await DisplayAlertAsync("Error", "Credenciales inválidas.", "OK");
            }

            }
            catch (Exception ex)
            {
                // Manejo de errores
                await DisplayAlertAsync("Error", $"Ocurrió un error: {ex.Message}", "OK");
                return;
            }


        }

        private async void OnForgotPasswordTapped(object sender, TappedEventArgs e)
        {
            // Acción al tocar "¿Olvidaste tu contraseña?"
            DisplayAlertAsync( "Recuperar Contraseña", "Se ha iniciado el proceso de recuperación de contraseña.", "OK");
            // Aquí deberías implementar la lógica para la recuperación de contraseña.


            
            // Navegamos a la página de recuperación de contraseña
            MainThread.BeginInvokeOnMainThread(async () =>
            {
                // Esperamos un momento a que el Shell esté listo en pantalla
                await Task.Delay(100);

                Application.Current.MainPage = new AppShell();
                // Navegamos a la página de recuperación
                await Shell.Current.GoToAsync("//Recupera");
            });

        }



        private async void ButtonRegistrarme_Clicked(object sender, EventArgs e)
        {
            // Acción al tocar "¿No tienes una cuenta? Regístrate"
            DisplayAlertAsync( "Proporcionanos tu ubicación", "Para seguir el proceso de registro sera necesario proporcionar tu ubicación", "OK");


            // Navegamos a la página de solcitud de ubicación
            MainThread.BeginInvokeOnMainThread(async () => 
        {
            // Esperamos un momento a que el Shell esté listo en pantalla
            await Task.Delay(100);
            // Navegamos a la página de ubicación
            Application.Current.MainPage = new AppShell();
            await Shell.Current.GoToAsync("//Ubicacion"); 
        });
           

        }

      
    }
}

using PlantillaDesktopAppAndroidIOS.Classes;
using PlantillaDesktopAppAndroidIOS.Service;

namespace PlantillaDesktopAppAndroidIOS.Pages.Funcionalidad;

public partial class SubAcciones : ContentPage
{
    // asignar el servicio de categorías
    private CategoriaService _categoria;
    public SubAcciones()
    {
        InitializeComponent();
    }



    private async void OnLogoutClicked(object sender, EventArgs e)
    {
        // Confirmar cierre de sesión
        bool result = await DisplayAlertAsync("Cerrar Sesión", "¿Deseas cerrar la sesión?", "Sí", "No");

        // Si el usuario confirma
        if (result)
        {
            // Cerrar sesión
            AuthService.Logout(); // 1. Se eliminan los datos (síncrono y rápido)

            // 2. Se redirige al Login (Asíncrono, se ejecuta después del Task.Delay si existe)
            MainThread.BeginInvokeOnMainThread(() =>
            {
                // Navegar a la página de inicio de sesión
                Application.Current.MainPage = new MainPage(_categoria);
            });
        }
    }

}
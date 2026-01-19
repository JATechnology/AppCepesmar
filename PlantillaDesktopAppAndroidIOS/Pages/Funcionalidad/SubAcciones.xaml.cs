using PlantillaDesktopAppAndroidIOS.Classes;
using PlantillaDesktopAppAndroidIOS.Service;

namespace PlantillaDesktopAppAndroidIOS.Pages.Funcionalidad;

public partial class SubAcciones : ContentPage
{

    private CategoriaService _categoria;
    public SubAcciones()
    {
        InitializeComponent();
    }



    private async void OnLogoutClicked(object sender, EventArgs e)
    {
        bool result = await DisplayAlertAsync("Cerrar Sesión", "¿Deseas cerrar la sesión?", "Sí", "No");

        if (result)
        {
            AuthService.Logout(); // 1. Se eliminan los datos (síncrono y rápido)

            // 2. Se redirige al Login (Asíncrono, se ejecuta después del Task.Delay si existe)
            MainThread.BeginInvokeOnMainThread(() =>
            {
                Application.Current.MainPage = new MainPage(_categoria);
            });
        }
    }

}
using CommunityToolkit.Mvvm.Input;
using PlantillaDesktopAppAndroidIOS.Interfaces;
using static PlantillaDesktopAppAndroidIOS.Data.DataController;

namespace PlantillaDesktopAppAndroidIOS.Pages;

public partial class Registro : ContentPage, IPublicPage
{
	public Registro()
	{
		InitializeComponent();
	}
    
        // Cambia tu método a esto exactamente:
       private async void AllowUbicationcita(object sender, EventArgs e)
    {

        // 1. Llamamos al método de permisos que definimos antes
        bool isPermissionGranted = await CheckLocationPermissions();

        if (isPermissionGranted)
        {
            await DisplayAlertAsync("Éxito", "Permisos concedidos. Ahora puedes continuar tu registro.", "OK");

            var localizacion=await GetCurrentLocation();

            // Guardamos en el objeto global de App
            App.RegistroActual.Ubicacion = localizacion[0].Latitude +","+ localizacion[0].Longitude;
            

            // Llama a la ruta registrada "subAcciones"
            MainThread.BeginInvokeOnMainThread(async () =>
            {
                // Esperamos un momento a que el Shell esté listo en pantalla
                await Task.Delay(100);
                await Shell.Current.GoToAsync("//SingUp");
            });

            // 2. Aquí podrías llamar al método para obtener la ubicación real
            // await GetCurrentLocation();
        }
        else
        {
            // Permisos denegados, muestra un mensaje al usuario
            await DisplayAlertAsync("Aviso", "No podemos continuar sin los permisos de ubicación.", "OK");
        }

    }

    // El método de permisos (copiado de la respuesta anterior)
    public async Task<bool> CheckLocationPermissions()
    {
        // Verificamos el estado actual del permiso
        var status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();
        // Si no está concedido, solicitamos el permiso
        if (status != PermissionStatus.Granted)
        {
            // Solicitar permiso
            status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
        }
        // Retornamos true si el permiso fue concedido
        return status == PermissionStatus.Granted;
    }

    private async Task<List<UbicacionUser>> GetCurrentLocation()
    {
        var location = await Geolocation.Default.GetLocationAsync(new GeolocationRequest(
            GeolocationAccuracy.Medium, TimeSpan.FromSeconds(10)));

        if (location != null)
        {
            //await DisplayAlert("Ubicación Obtenida",
            //    $"Lat: {location.Latitude}, Long: {location.Longitude}", "Genial");

            return new List<UbicacionUser>
            {
                new UbicacionUser
                {
                    Latitude = location.Latitude.ToString(),
                    Longitude = location.Longitude.ToString()
                }
            };
            // Aquí podrías navegar a la siguiente interfaz si quisieras
            // await Shell.Current.GoToAsync("//SiguientePagina");
        }
        return null;
    }



    protected override bool OnBackButtonPressed()
    {
        // Como este código solo vive en MainPage, NO afectará a otras páginas.
        Dispatcher.Dispatch(async () =>
        {
            // Verificamos que el Shell aún exista para evitar el error de 'Object Disposed'
            if (Shell.Current != null)
            {
                // Mostramos una alerta de confirmación
                bool answer = await Shell.Current.DisplayAlertAsync("Confirmación", "¿Regresar al inicio?", "Sí", "No");
                if (answer)
                {
                    // Navegamos a la página principal
                    await Shell.Current.GoToAsync("//MainPage");
                }
            }
        });

        return true; // Siempre bloqueamos el cierre directo en esta página
    }


    // Evento al hacer clic en "Leer Términos y Condiciones"
    private async void OnAvisoTapped(object sender, EventArgs e)
    {
        // Aquí podrías abrir un PDF o una URL
        await Launcher.Default.OpenAsync("https://tusitio.com/terminos");
    }


}
using CommunityToolkit.Mvvm.Messaging;
using PlantillaDesktopAppAndroidIOS.Data;
using PlantillaDesktopAppAndroidIOS.Service;
using SQLite;
using System.Diagnostics;
using System.Security.Cryptography;
using static PlantillaDesktopAppAndroidIOS.Data.DataController;

namespace PlantillaDesktopAppAndroidIOS.Pages.Espera;

public partial class LoadingPage : ContentPage
{

    //Servicio de categorías    
    private CategoriaService _categoria;

    // Constructor
    public LoadingPage()
	{
		InitializeComponent();
        // Inicializar el servicio de categorías direccionando a la base de datos local
        string dbPath = Path.Combine(FileSystem.AppDataDirectory, "mariscos.db3");
        // Asignar la instancia del servicio de categorías
        _categoria = new CategoriaService(dbPath);

    }
    // Método que se ejecuta al aparecer la página
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // 1. Verificar conexión a Internet
        NetworkAccess accessType = Connectivity.Current.NetworkAccess;

        // Si no hay acceso a Internet
        if (accessType != NetworkAccess.Internet)
        {
            // Si no hay internet, avisamos y pasamos al menú con datos locales
            LblEstado.Text = "Sin conexión. Cargando modo offline...";
            await Task.Delay(20);
            await IrAlMenu();
            return;
        }

        try
        {
            // Hay conexión a Internet
            LblEstado.Text = "Sincronizando con el servidor...";

            // 2. Intentar sincronizar (timeout de 10 segundos para no dejar al usuario esperando siempre)
            var syncTask = App.BannerService.SincronizarBannersDesdeApiAsync();
            var delayTask = Task.Delay(100); // 10 segundos máximo

            // Iniciamos el proceso de carga de datos
            await IniciarProcesoDeCarga();




            // Esperamos a que la sincronización termine o se agote el tiempo
            Task completedTask = await Task.WhenAny(syncTask, delayTask);



            // 3. Actualizar el estado según el resultado
            if (completedTask == delayTask)
            {
                // Timeout alcanzado
                LblEstado.Text = "La conexión está lenta, entrando...";
                await Task.Delay(10);
            }
            else
            {
                // Sincronización exitosa
                LblEstado.Text = "¡Sincronización completa!";
                await Task.Delay(50);
            }
        }
        catch (Exception ex)
        {
            // Manejo de errores generales
            System.Diagnostics.Debug.WriteLine($"Error de red: {ex.Message}");
            LblEstado.Text = "Error de red. Usando datos previos...";
            await Task.Delay(150);
        }
        finally
        {
            // Finalmente, navegamos al menú principal
            await IrAlMenu();
        }
    }
    // Navegar al menú principal
    private async Task IrAlMenu()
    {
        // Navegación absoluta para limpiar la memoria de la LoadingPage
        await Shell.Current.GoToAsync("//MainPage");
    }

    // Iniciar el proceso de carga y sincronización de datos
    private async Task IniciarProcesoDeCarga()
    {
        try
        {
        

            // 1. PRIMERO: Preparamos la estructura de la base de datos (tablas)
            await _categoria.InicializarAsync();

            // 2. SEGUNDO: Descargamos de la API y comparamos CheckSums
            // Esto llena la BD local con los datos más recientes
            await _categoria.SincronizarTodoAsync();

            // 3. TERCERO: Una vez que la BD está lista, saltamos al menú
            // Pasamos la instancia del servicio para reutilizar la conexión
            // Paso de parametros a la nueva página
            await Navigation.PushAsync(new MainPage(_categoria));
            // retorno a la página principal
            await Shell.Current.GoToAsync("//MainPage");
        }
        catch (Exception ex)
        {
            // Si algo falla, puedes decidir si mandarlo al menú en modo offline
            Debug.WriteLine($"Error en carga: {ex.Message}");
            //await Navigation.PushAsync(new MenuPrincipal(_categoria));
            await Shell.Current.GoToAsync("//MainPage");
        }
    }





}





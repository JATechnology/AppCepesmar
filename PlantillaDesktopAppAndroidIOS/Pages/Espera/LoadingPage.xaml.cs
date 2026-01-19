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

    readonly PressRepository service = new PressRepository();
    private SQLiteAsyncConnection _database;
    private CategoriaService _categoria;
    private readonly string _dbPath;



    public LoadingPage()
	{
		InitializeComponent();

        string dbPath = Path.Combine(FileSystem.AppDataDirectory, "mariscos.db3");
        _categoria = new CategoriaService(dbPath);

    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // 1. Verificar conexión a Internet
        NetworkAccess accessType = Connectivity.Current.NetworkAccess;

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
            LblEstado.Text = "Sincronizando con el servidor...";

            // 2. Intentar sincronizar (timeout de 10 segundos para no dejar al usuario esperando siempre)
            var syncTask = App.BannerService.SincronizarBannersDesdeApiAsync();
            var delayTask = Task.Delay(100); // 10 segundos máximo


            await IniciarProcesoDeCarga();




            // Esperamos a que la sincronización termine o se agote el tiempo
            Task completedTask = await Task.WhenAny(syncTask, delayTask);




            if (completedTask == delayTask)
            {
                LblEstado.Text = "La conexión está lenta, entrando...";
                await Task.Delay(10);
            }
            else
            {
                LblEstado.Text = "¡Sincronización completa!";
                await Task.Delay(50);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error de red: {ex.Message}");
            LblEstado.Text = "Error de red. Usando datos previos...";
            await Task.Delay(150);
        }
        finally
        {
            await IrAlMenu();
        }
    }

    private async Task IrAlMenu()
    {
        // Navegación absoluta para limpiar la memoria de la LoadingPage
        await Shell.Current.GoToAsync("//MainPage");
    }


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
            
            await Navigation.PushAsync(new MainPage(_categoria));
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





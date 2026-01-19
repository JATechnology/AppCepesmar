using CommunityToolkit.Mvvm.Messaging;
using CommunityToolkit.Mvvm.Messaging.Messages;
using Microsoft.Maui.Controls;
using Newtonsoft.Json;
using PlantillaDesktopAppAndroidIOS.Classes;
using PlantillaDesktopAppAndroidIOS.Data;
using PlantillaDesktopAppAndroidIOS.Service;
using System.Collections.ObjectModel;
using System.Windows.Input;
using static PlantillaDesktopAppAndroidIOS.Data.DataController;


namespace PlantillaDesktopAppAndroidIOS.Pages;

public partial class MenuPrincipal : Menus.BaseMenu
{

    // Esta es la fuente de datos para el Carrusel
    // Colección observable que notifica a la UI cuando cambian los datos
    public ObservableCollection<BannerModel> MisBanners { get; set; } = new();

    // Timer para el auto-scroll del carrusel
    private System.Timers.Timer _timer;
    // Servicio de categorías
    private CategoriaService _categoria;
    // Propiedad para controlar el estado de refresco
    private bool _isRefreshing;

    // Propiedad pública para el estado de refresco
    public bool IsRefreshing
    {
        // Getter y Setter
        get => _isRefreshing;
        set
        {
            _isRefreshing = value;
            OnPropertyChanged(); // Notifica al XAML que el valor cambió
        }
    }

    // Servicios web de obtencion de imagenes
    readonly PressRepository service = new PressRepository();

    // Constructor que recibe el servicio de categorías
    public MenuPrincipal(CategoriaService categoriaService)
    {
        InitializeComponent();
        BindingContext = this;


        // 3. Asignamos el valor. Aquí es donde deja de ser NULL
        _categoria = categoriaService;

    }


    protected override async void OnAppearing()
    {
        base.OnAppearing();


        // En iOS, 500ms es un tiempo más seguro para asegurar que el Layout terminó
        await Task.Delay(Microsoft.Maui.Devices.DeviceInfo.Platform == Microsoft.Maui.Devices.DevicePlatform.iOS ? 500 : 300);

        // Iniciamos la carga de datos en segundo plano
        CargarDatosEnSegundoPlano();
        // Iniciamos la auto-reproducción del carrusel
        IniciarAutoReproduccion();

        // Cargamos las categorías y las imágenes para el menú principal
        var datos = await _categoria.GetMenuEstructuradoAsync();
        // Asignamos la fuente de datos al CollectionView
        MiCollectionView.ItemsSource = datos;
    }

    // Detener el timer cuando la página desaparece
    protected override void OnDisappearing()
    {
        // Llamamos al método base
        base.OnDisappearing();
        // Detenemos el timer para liberar recursos
        if (_timer != null)
        {
            _timer.Stop();
            _timer.Dispose();
            _timer = null;
        }
        // Detenemos la auto-reproducción del carrusel
        DetenerAutoReproduccion();
    }

    /*-------------------------------------------------Inicio de zona de Banners-----------------------------------------------------------------------------*/
    // Método para cargar datos en segundo plano
    private async void CargarDatosEnSegundoPlano()
    {
        try
        {
            // 1. Mostrar un estado inicial (opcional: podrías activar un ActivityIndicator aquí)
            CarouselBannerse.Opacity = 0;

            // 2. Ejecutar la carga pesada en un hilo de fondo (Background Thread)
            // Esto evita que el método bloquee la navegación desde el Login
            var listaBanners = await Task.Run(async () =>
            {
                // Consultamos la base de datos local
                return await App.BannerService.GetBannersLocalesAsync();
            });

            // 3. Regresar al hilo principal para actualizar la UI
            MainThread.BeginInvokeOnMainThread(async () =>
            {
                // Verificamos que la lista no sea nula o vacía
                if (listaBanners != null && listaBanners.Any())
                {
                    // Asignamos la fuente de datos
                    CarouselBannerse.ItemsSource = listaBanners;

                    // Aplicamos la transición suave que planeamos al inicio
                    await CarouselBannerse.FadeToAsync(1, 500, Easing.CubicIn);
                }
            });

            // Dentro de SincronizarTodoAsync, después del loop de guardado:
            BannerService.LimpiarCache();
            // 4. Enviar mensaje para refrescar banners en otras partes de la app
            WeakReferenceMessenger.Default.Send(new RefreshBannersMessage(true));
        }
        catch (Exception ex)
        {
            // Manejo de errores (opcional)
            System.Diagnostics.Debug.WriteLine($"Error cargando banners: {ex.Message}");
        }
    }

    // Método para iniciar el movimiento automático
    private void IniciarAutoReproduccion()
    {
        // Si ya existe un timer, lo limpiamos antes de crear uno nuevo
        DetenerAutoReproduccion();

        // Creamos un nuevo timer
        _timer = new System.Timers.Timer(5000); // 5 segundos
        // Evento que se dispara cada vez que el timer se activa
        _timer.Elapsed += (s, e) =>
        {
            // Volvemos al hilo principal para actualizar la UI
            MainThread.BeginInvokeOnMainThread(() =>
            {
                try
                {
                    // Verificamos que haya elementos en el carrusel
                    if (CarouselBannerse.ItemsSource is System.Collections.ICollection lista)
                    {
                        // Calculamos el siguiente índice de forma circular
                        int siguienteIndex = (CarouselBannerse.Position + 1) % lista.Count;
                        // Actualizamos la posición del carrusel
                        CarouselBannerse.Position = siguienteIndex;
                    }
                }
                catch (ObjectDisposedException) { /* Proteccion contra cierre de app */ }
            });
        };
        // Configuramos el timer
        _timer.AutoReset = true;
        // Habilitamos el timer
        _timer.Enabled = true;
    }

    // Método para detener el movimiento automático
    private void DetenerAutoReproduccion()
    {
        // Si el timer existe, lo detenemos y liberamos
        if (_timer != null)
        {
            _timer.Stop();
            _timer.Dispose();
            _timer = null;
        }
    }

    // Este evento se dispara cuando el usuario mueve el carrusel
    private void OnCarouselScrolled(object sender, ItemsViewScrolledEventArgs e)
    {
        // Si el movimiento fue causado por el usuario (o incluso por el timer)
        // Reiniciamos el tiempo para que siempre espere 5 segundos completos desde el último movimiento
        if (_timer != null)
        {
            _timer.Stop();
            _timer.Start();
        }
    }




   


    private async Task CargarBanners()
    {
        // Tipo de imagen a cargar
        string tipo = "Banner";
        try
        {
            // 1. Obtener datos de SQLite (creado en el paso anterior)
            var lista = service.getImages(tipo);

            // IMPORTANTE: Toda actualización de UI debe ir aquí
            MainThread.BeginInvokeOnMainThread(() =>
            {
                // 2. Limpiamos la colección antes de agregar nuevos elementos
                MisBanners.Clear();
                // 3. Recorremos la lista y agregamos a la colección observable
                foreach (var banner in lista)
                {
                    // Creamos una nueva instancia de BannerModel
                    var nuevoBanner = new BannerModel
                {
                    // Copia los valores de una clase a la otra
                    Id = banner.ImgID,
                    DatosImagen = banner.Imagen, // Asegúrate que los nombres coincidan
                    RutaDestino = banner.DestinoImagen // O el campo que uses para el link
                };
                    // Agregamos el nuevo banner a la colección observable
                    MisBanners.Add(nuevoBanner);
                }
            });
        }
        catch (Exception ex)
        {
            // Manejo de errores
            await DisplayAlertAsync("Error", "No se pudieron cargar los banners: " + ex.Message, "OK");
        }
    }


    // Comando para refrescar los banners
    public ICommand RefreshCommand => new Command(async () =>
    {
        // 1. Empezamos a refrescar (el círculo aparece)
        IsRefreshing = true;

        try
        {
            // 2. Sincronizamos con la base de datos o API
            await App.BannerService.SincronizarBannersDesdeApiAsync();
            await CargarBanners();
        }
        finally
        {
            // 3. Pase lo que pase, apagamos el círculo de carga al final
            IsRefreshing = false;
        }
    });

    // Evento que se dispara al tocar un banner
    private async void OnBannerTapped(object sender, TappedEventArgs e)
    {
        // Obtenemos la ruta (ej: "PromocionesPage")
        string ruta = e.Parameter as string;

        if (!string.IsNullOrEmpty(ruta))
        {
            // Añadimos una pequeña vibración o feedback visual (opcional)
            HapticFeedback.Default.Perform(HapticFeedbackType.Click);

            // Navegamos
            await Shell.Current.GoToAsync(ruta);
        }
    }


    /*-------------------------------------------------Fin de zona de Banners-----------------------------------------------------------------------------*/






    private CategoriaService _categoriaz;

    private async void OnLogoutClicked(object sender, EventArgs e)
    {
        bool result = await DisplayAlertAsync("Cerrar Sesión", "¿Deseas cerrar la sesión?", "Sí", "No");

        if (result)
        {
            // 1. Cerrar sesión y limpiar SecureStorage
            AuthService.Logout();

            // 2. Redirigir a la página de Login
            Application.Current.MainPage = new MainPage(_categoriaz);
        }
    }

    private async void Btn2_Clicked(object sender, EventArgs e)
    {
        // 💡 Paso 1: Verificación de Shell.Current (para evitar el NullReferenceException)
        if (Shell.Current == null)
        {
            // Esto indica que la página no se cargó a través del AppShell.
            await DisplayAlertAsync("Error de Navegación", "El sistema de navegación (Shell) no está activo.", "OK");
            return;
        }

        // 💡 Paso 2: Llamada a la ruta. Debe coincidir con el registro.
        try
        {
            // Llama a la ruta registrada "subAcciones"
            await Shell.Current.GoToAsync("subAcciones");
        }
        catch (Exception ex)
        {
            // Si la ruta no se encuentra, este catch se activa (o lanza un ShellUriNotFoundException)
            await DisplayAlertAsync("Error de Ruta", $"No se pudo navegar a 'subAcciones'. Error: {ex.Message}", "OK");
            Console.WriteLine($"Error de Navegación a SubAcciones: {ex.ToString()}");
        }

    }

    private async void OnImagenTapped(object sender, TappedEventArgs e)
    {
        // Obtenemos el objeto que vinculamos en el CommandParameter
        var imagenData = e.Parameter as DataController.Cat_Imagenes;

        if (imagenData != null)
        {
            // Ejemplo: Navegar a una página de detalles enviando la imagen
            // await Navigation.PushAsync(new DetalleProductoPage(imagenData));

            await DisplayAlertAsync("Acción", $"Abriendo detalle de: {imagenData.TitutoImagen}", "Cerrar");
        }
    }



}
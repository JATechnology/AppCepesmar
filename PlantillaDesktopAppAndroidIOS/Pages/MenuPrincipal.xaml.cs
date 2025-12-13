using PlantillaDesktopAppAndroidIOS.Classes;


namespace PlantillaDesktopAppAndroidIOS.Pages;

public partial class MenuPrincipal : ContentPage
{
	public MenuPrincipal()
	{
		InitializeComponent();


        var tb = ToolbarItems.ToArray();
        ToolbarItems.Clear();
        foreach (var item in tb)
            ToolbarItems.Add(item);
        LoadUserInfo();

    }

    //SALIR DE APP
    private async void LoadUserInfo()
    {
        // 🔑 Obtener el dato del usuario en cualquier momento y en cualquier plataforma
        string currentUserName = await AuthService.GetCurrentUserNameAsync();

        if (!string.IsNullOrEmpty(currentUserName))
        {
            // Asigna el nombre a una etiqueta o lo usa para la lógica de la UI
            // Assuming you have a Label named WelcomeLabel in your XAML
            // WelcomeLabel.Text = $"Hola, {currentUserName}!";
            Console.WriteLine($"Usuario actual: {currentUserName}");
        }
    }




    private async void OnLogoutClicked(object sender, EventArgs e)
    {
        bool result = await DisplayAlertAsync("Cerrar Sesión", "¿Deseas cerrar la sesión?", "Sí", "No");

        if (result)
        {
            // 1. Cerrar sesión y limpiar SecureStorage
            AuthService.Logout();

            // 2. Redirigir a la página de Login
            Application.Current.MainPage = new MainPage();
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
}
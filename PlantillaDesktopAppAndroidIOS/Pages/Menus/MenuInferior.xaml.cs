namespace PlantillaDesktopAppAndroidIOS.Pages.Menus;

public partial class MenuInferior : ContentView
{
	public MenuInferior()
	{
		InitializeComponent();
	}

    // Acciones para el boton de Home
    private async void OnHomeClicked(object sender, EventArgs e)
    {
        // Navega a la página principal si no estás en ella
        // Usamos un chequeo simple para no re-abrir la misma página
        if (Shell.Current?.CurrentPage is not Pages.MainPage)
        {
            await Shell.Current.GoToAsync("//MenuPrincipal");
        }
    }
    // Acciones para el boton de Sucursales 
    private async void OnSucursalesClicked(object sender, EventArgs e)
    {
       // await Navigation.PushAsync(new Pages.SucursalesPage());
    }
    // Acciones para el boton de Contacto
    private async void OnContactoClicked(object sender, EventArgs e)
    {
       // await Navigation.PushAsync(new Pages.ContactoPage());
    }
}

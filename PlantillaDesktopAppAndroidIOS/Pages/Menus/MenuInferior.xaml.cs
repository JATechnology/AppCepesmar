namespace PlantillaDesktopAppAndroidIOS.Pages.Menus;

public partial class MenuInferior : ContentView
{
	public MenuInferior()
	{
		InitializeComponent();
	}


    private async void OnHomeClicked(object sender, EventArgs e)
    {
        // Navega a la página principal si no estás en ella
        // Usamos un chequeo simple para no re-abrir la misma página
        if (Shell.Current?.CurrentPage is not Pages.MainPage)
        {
           // await Navigation.PushAsync(new Pages.MainPage());
        }
    }

    private async void OnSucursalesClicked(object sender, EventArgs e)
    {
       // await Navigation.PushAsync(new Pages.SucursalesPage());
    }

    private async void OnContactoClicked(object sender, EventArgs e)
    {
       // await Navigation.PushAsync(new Pages.ContactoPage());
    }
}

namespace PlantillaDesktopAppAndroidIOS.Pages.AccionesSignUp;

public partial class RegistrationSuccessPage : ContentPage
{
	public RegistrationSuccessPage()
	{
		InitializeComponent();
	}

    private async void OnTerminarClicked(object sender, EventArgs e)
    {
        // 1. Efecto visual de pulsación
        await BtnTerminar.ScaleTo(0.95, 50);
        await BtnTerminar.ScaleTo(1.0, 50);

        // 2. Cambio radical de navegación: 
        // Eliminamos toda la pila de registro y enviamos al Home principal.
        Application.Current.MainPage = new AppShell();
    }

    protected override bool OnBackButtonPressed()
    {
        // Evitamos que el usuario regrese a la pantalla de validación de código
        return true;
    }
}

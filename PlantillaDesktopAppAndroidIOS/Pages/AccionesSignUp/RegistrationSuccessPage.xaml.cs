namespace PlantillaDesktopAppAndroidIOS.Pages.AccionesSignUp;

public partial class RegistrationSuccessPage : ContentPage
{
	public RegistrationSuccessPage()
	{
		InitializeComponent();
	}

    // Evento al pulsar el botón "Terminar"
    private async void OnTerminarClicked(object sender, EventArgs e)
    {
        // Acciones al pulsar el botón "Terminar"
        // 1. Efecto visual de pulsación
        await BtnTerminar.ScaleTo(0.95, 50);
        await BtnTerminar.ScaleTo(1.0, 50);

        // 2. Cambio radical de navegación: 
        // Eliminamos toda la pila de registro y enviamos al Home principal.
        Application.Current.MainPage = new AppShell();
    }
    // Sobrescribimos el comportamiento del botón "Atrás" del dispositivo
    protected override bool OnBackButtonPressed()
    {
        // Evitamos que el usuario regrese a la pantalla de validación de código
        return true;
    }
}

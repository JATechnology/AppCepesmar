namespace PlantillaDesktopAppAndroidIOS.Pages.AccionesSignUp;

public partial class TermsPage : ContentPage
{
	public TermsPage()
	{
		InitializeComponent();
	}

    // Se ejecuta cada vez que alguien marca o desmarca un checkbox
    private void OnCheckboxChanged(object sender, CheckedChangedEventArgs e)
    {
        ValidarFormulario();
    }

    private void ValidarFormulario()
    {
        // El botón solo se habilita si ambos están checked
        bool ambosAceptados = CheckTerms1.IsChecked && CheckTerms2.IsChecked;

        if (ambosAceptados)
        {
            BtnAceptar.IsEnabled = true;
            BtnAceptar.BackgroundColor = Color.FromArgb("#79A6D2");
        }
        else
        {
            BtnAceptar.IsEnabled = false;
            BtnAceptar.BackgroundColor = Colors.Gray;
        }
    }

    private async void OnLeerTerminosClicked(object sender, EventArgs e)
    {
        // Aquí podrías abrir un PDF o una URL
        await Launcher.Default.OpenAsync("https://tusitio.com/terminos");
    }

    private async void OnAceptarClicked(object sender, EventArgs e)
    {
        if (CheckTerms1.IsChecked && CheckTerms2.IsChecked)
        {
            await DisplayAlert("¡Atención!", "Has Aceptado los términos y condiciones.", "Siguiente");

            // Navegación final al AppShell principal
            await Shell.Current.GoToAsync("//VersPagina");
            
        }
        else
        {
            // Efecto de sacudida si intentan forzar el clic
            await ShakeElement(BtnAceptar);
        }
    }

    private async Task ShakeElement(VisualElement element)
    {
        uint duration = 50;
        uint distance = 10;
        await element.TranslateTo(-distance, 0, duration);
        await element.TranslateTo(distance, 0, duration);
        await element.TranslateTo(-distance, 0, duration);
        await element.TranslateTo(distance, 0, duration);
        await element.TranslateTo(0, 0, duration);
    }
}

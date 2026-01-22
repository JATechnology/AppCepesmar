using PlantillaDesktopAppAndroidIOS.Data;

namespace PlantillaDesktopAppAndroidIOS.Pages.AccionesSignUp;

public partial class TermsPage : ContentPage
{
	public TermsPage()
	{
		InitializeComponent();
	}
    // Instancia del repositorio de servicios (simulado)
    PressRepository serviapp = new PressRepository();
    // Se ejecuta cada vez que alguien marca o desmarca un checkbox
    private void OnCheckboxChanged(object sender, CheckedChangedEventArgs e)
    {
        ValidarFormulario();
    }
    // Lógica para habilitar o deshabilitar el botón Aceptar
    private void ValidarFormulario()
    {
        // El botón solo se habilita si ambos están checked
        bool ambosAceptados = CheckTerms1.IsChecked && CheckTerms2.IsChecked;

        // Actualizamos el estado del botón
        if (ambosAceptados)
        {
            // Habilitar el botón
            BtnAceptar.IsEnabled = true;
            // Cambiar color de fondo a azul
            BtnAceptar.BackgroundColor = Color.FromArgb("#79A6D2");
        }
        else
        {
            // Deshabilitar el botón
            BtnAceptar.IsEnabled = false;
            // Cambiar color de fondo a gris
            BtnAceptar.BackgroundColor = Colors.Gray;
        }
    }
    // cuando se toca el aviso de términos
    private async void OnAvisoTapped(object sender, EventArgs e)
    {
        // Aquí podrías abrir un PDF o una URL
        await Launcher.Default.OpenAsync("https://tusitio.com/terminos");
    }


    // Evento al hacer clic en "Leer Términos y Condiciones"
    private async void OnLeerTerminosClicked(object sender, EventArgs e)
    {
        // Aquí podrías abrir un PDF o una URL
        await Launcher.Default.OpenAsync("https://tusitio.com/terminos");
    }
    // Evento al hacer clic en el botón Aceptar
    private async void OnAceptarClicked(object sender, EventArgs e)
    {
        // Verificamos nuevamente si ambos checkboxes están marcados
        if (CheckTerms1.IsChecked && CheckTerms2.IsChecked)
        {


            // Mostrar alerta de confirmación
            await DisplayAlertAsync("¡Atención!", "Has Aceptado los términos y condiciones.", "Siguiente");
            App.RegistroActual.TerminosCondiciones = true;

            // Llamada al servicio para tokenizar el correo
            serviapp.Tokenizar(App.RegistroActual.Correo);


            // Navegación final al AppShell principal
            await Shell.Current.GoToAsync("//VersPagina");
            
        }
        else
        {
            // Efecto de sacudida si intentan forzar el clic
            await ShakeElement(BtnAceptar);
        }
    }

    // Método para sacudir un elemento visual
    private async Task ShakeElement(VisualElement element)
    {
        // Sacudir el elemento horizontalmente
        uint duration = 50;
        uint distance = 10;
        // Realizamos varios movimientos para simular la sacudida
        await element.TranslateTo(-distance, 0, duration);
        await element.TranslateTo(distance, 0, duration);
        await element.TranslateTo(-distance, 0, duration);
        await element.TranslateTo(distance, 0, duration);
        await element.TranslateTo(0, 0, duration);
    }
}

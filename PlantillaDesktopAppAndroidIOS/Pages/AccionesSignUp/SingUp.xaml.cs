using PlantillaDesktopAppAndroidIOS.Interfaces;
using System.Text.RegularExpressions;

namespace PlantillaDesktopAppAndroidIOS.Pages.AccionesSignUp;

public partial class SingUp : ContentPage , IPublicPage
{
	public SingUp()
	{
		InitializeComponent();
	}


    // Evento para el botón "Confirmar"
    private async void OnConfirmarClicked(object sender, EventArgs e)
    {
        // Validación básica de campos vacíos
        if (string.IsNullOrWhiteSpace(EntryNombre.Text) || string.IsNullOrWhiteSpace(EntryEmail.Text))
        {
            //  Muestra un mensaje de error si los campos obligatorios están vacíos
            await DisplayAlertAsync("Error", "Por favor completa los campos obligatorios.", "OK");
            return;
        }

        // Validación de Email con Regex
        string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
        // Verifica si el email coincide con el patrón
        bool isEmailValid = Regex.IsMatch(EntryEmail.Text, emailPattern);

        // Muestra u oculta el mensaje de error según la validez del email
        if (!isEmailValid)
        {
            // Muestra un mensaje de error si el email no es válido
            LabelErrorEmail.IsVisible = true;
            return;
        }
        // Oculta el mensaje de error si el email es válido
        LabelErrorEmail.IsVisible = false;

        App.RegistroActual.Nombre = EntryNombre.Text;
        App.RegistroActual.Apellidos = EntryApellidos.Text;
        App.RegistroActual.Correo = EntryEmail.Text ;
        App.RegistroActual.Telefono = EntryTelefono.Text;
        App.RegistroActual.CodigoPromocion = EntryPromo.Text;

        // Aquí iría tu lógica para guardar los datos
        await DisplayAlertAsync("Éxito", $"Bienvenido {EntryNombre.Text}, registro completado.", "OK");
        // await Shell.Current.GoToAsync("//public_main");

        // Llama a la ruta registrada "subAcciones"
        MainThread.BeginInvokeOnMainThread(async () =>
        {
            // Esperamos un momento a que el Shell esté listo en pantalla
            await Task.Delay(100);
            // Navegamos a la página Cumpleaños
            await Shell.Current.GoToAsync("//Cumplevista");
        });

    }

    // Evento para el enlace "Aviso de Privacidad"
    private async void OnAvisoPrivacidadTapped(object sender, EventArgs e)
    {
        // Aquí podrías abrir un sitio web o navegar a otra página
        await DisplayAlertAsync("Aviso de Privacidad", "Aquí va el texto legal de tu empresa...", "Entendido");
    }


    private async void OnAvisoTapped(object sender, EventArgs e)
    {
        // Aquí podrías abrir un PDF o una URL
        await Launcher.Default.OpenAsync("https://tusitio.com/terminos");
    }


    // Sobrescribimos el comportamiento del botón de retroceso
    protected override bool OnBackButtonPressed()
    {
        // Como este código solo vive en MainPage, NO afectará a otras páginas.
        Dispatcher.Dispatch(async () =>
        {
            // Verificamos que el Shell aún exista para evitar el error de 'Object Disposed'
            if (Shell.Current != null)
            {
                // Mostramos una alerta de confirmación
                bool answer = await Shell.Current.DisplayAlert("Confirmación", "¿Regresar al inicio?", "Sí", "No");
                if (answer)
                {
                    // Navegamos a la página principal registrada en el Shell
                    await Shell.Current.GoToAsync("//MainPage");
                }
            }
        });

        return true; // Siempre bloqueamos el cierre directo en esta página
    }

}
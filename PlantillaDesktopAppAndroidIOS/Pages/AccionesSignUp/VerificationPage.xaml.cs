using PlantillaDesktopAppAndroidIOS.Data;
using PlantillaDesktopAppAndroidIOS.Interfaces;
using static System.Runtime.CompilerServices.RuntimeHelpers;

namespace PlantillaDesktopAppAndroidIOS.Pages.AccionesSignUp;

public partial class VerificationPage : ContentPage, IPublicPage
{
    // Temporizador de 30 segundos para reenviar código
    private int _secondsLeft = 60;
    private bool _canResend = false;
    // Instancia del repositorio de servicios (simulado)
    PressRepository serviapp = new PressRepository();
    public VerificationPage()
	{
		InitializeComponent();
        // Iniciar el temporizador al cargar la página
        StartCountdown();
    }
    // Método para iniciar el temporizador de 30 segundos
    private async void StartCountdown()
    {
        // Reiniciar el temporizador
        _secondsLeft = 30;
        // Deshabilitar el botón de reenviar
        _canResend = false;
        // Actualizar la interfaz
        BtnResend.Opacity = 0.5;
        BtnResend.InputTransparent = true; // Deshabilita el click

        // Contar hacia atrás
        while (_secondsLeft > 0)
        {
            // Actualizar el texto del temporizador
            LblTimer.Text = $"Podrás solicitar un nuevo código en {_secondsLeft}s";
            // Esperar 1 segundo
            await Task.Delay(1000);
            // Disminuir el contador
            _secondsLeft--;
        }
        // Habilitar el botón de reenviar
        LblTimer.Text = "Ya puedes solicitar un nuevo código";
        BtnResend.Opacity = 1.0;
        BtnResend.InputTransparent = false; // Habilita el click
        _canResend = true;
    }
    // Evento al tocar el botón de reenviar código
    private void OnResendCodeTapped(object sender, EventArgs e)
    {
        // Lógica para reenviar el correo aquí
        DisplayAlertAsync("Enviado", "Se ha enviado un nuevo código a tu correo.", "OK");
        StartCountdown(); // Reinicia el timer
    }
    // Evento al tocar el botón de validar código
    private async void OnValidateClicked(object sender, EventArgs e)
    {
        // Obtener el código ingresado
        string code = EntryCode.Text;

        // Llamada al servicio para des-tokenizar y validar el código
        var destok =serviapp.DesTokenizar(code);


        // Simulación de validación (ejemplo: el código correcto es 123456)
        if (destok[0].Resultado.Contains("EXITO"))
        {
            // Código correcto
            LblError.IsVisible = false;



            serviapp.RegistroUsuario(App.RegistroActual.Ubicacion, App.RegistroActual.Nombre, App.RegistroActual.Apellidos, App.RegistroActual.Correo, App.RegistroActual.Telefono, App.RegistroActual.CodigoPromocion, App.RegistroActual.FechaNacimiento, App.RegistroActual.TerminosCondiciones,true, App.RegistroActual.pass);


            // Mostrar mensaje de éxito
            await DisplayAlertAsync("¡Bienvenido!", "Código se ha validado correctamente. Ahora podras ingresar.", "Finalizar");

            // Navegar a la pantalla final de éxito o al Home
            await Shell.Current.GoToAsync("//RegistrationSuccessPagina");
            
        }
        else
        {
            // Código incorrecto
            LblError.IsVisible = true;
            // Efecto visual de sacudida que creamos antes
            await ShakeElement(EntryCode);
        }
    }

    // Método para sacudir un elemento visual (efecto de error)
    private async Task ShakeElement(VisualElement element)
    {
        // Sacudir el elemento horizontalmente
        uint duration = 50;
        uint distance = 10;
        // Realizamos 4 movimientos de ida y vuelta
        await element.TranslateTo(-distance, 0, duration);
        await element.TranslateTo(distance, 0, duration);
        await element.TranslateTo(-distance, 0, duration);
        await element.TranslateTo(distance, 0, duration);
        await element.TranslateTo(0, 0, duration);
    }
}


using PlantillaDesktopAppAndroidIOS.Interfaces;
using static System.Runtime.CompilerServices.RuntimeHelpers;

namespace PlantillaDesktopAppAndroidIOS.Pages.AccionesSignUp;

public partial class VerificationPage : ContentPage, IPublicPage
{

    private int _secondsLeft = 30;
    private bool _canResend = false;
    public VerificationPage()
	{
		InitializeComponent();
        StartCountdown();
    }

    private async void StartCountdown()
    {
        _secondsLeft = 30;
        _canResend = false;
        BtnResend.Opacity = 0.5;
        BtnResend.InputTransparent = true; // Deshabilita el click

        while (_secondsLeft > 0)
        {
            LblTimer.Text = $"Podrás solicitar un nuevo código en {_secondsLeft}s";
            await Task.Delay(1000);
            _secondsLeft--;
        }

        LblTimer.Text = "Ya puedes solicitar un nuevo código";
        BtnResend.Opacity = 1.0;
        BtnResend.InputTransparent = false; // Habilita el click
        _canResend = true;
    }

    private void OnResendCodeTapped(object sender, EventArgs e)
    {
        // Lógica para reenviar el correo aquí
        DisplayAlert("Enviado", "Se ha enviado un nuevo código a tu correo.", "OK");
        StartCountdown(); // Reinicia el timer
    }

    private async void OnValidateClicked(object sender, EventArgs e)
    {
        string code = EntryCode.Text;

        // Simulación de validación (ejemplo: el código correcto es 123456)
        if (code == "123456")
        {
            LblError.IsVisible = false;
            await DisplayAlert("¡Bienvenido!", "Código se ha validado correctamente. Ahora podras ingresar.", "Finalizar");

            // Navegar a la pantalla final de éxito o al Home
            await Shell.Current.GoToAsync("//RegistrationSuccessPagina");
            
        }
        else
        {
            LblError.IsVisible = true;
            // Efecto visual de sacudida que creamos antes
            await ShakeElement(EntryCode);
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


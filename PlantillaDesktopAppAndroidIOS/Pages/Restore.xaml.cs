using PlantillaDesktopAppAndroidIOS.Interfaces;
using PlantillaDesktopAppAndroidIOS.Pages.AccionesSignUp;

namespace PlantillaDesktopAppAndroidIOS.Pages;
public enum VerificationMode { Registro, Recuperacion }
public partial class Restore : ContentPage, IPublicPage
{


    private VerificationMode _mode;

    // Constructor vacío para que MAUI no falle al activarlo
    public Restore() : this(VerificationMode.Registro)
    {
    }

    // Tu constructor con parámetros
    public Restore(VerificationMode mode)
    {
        InitializeComponent();
        _mode = mode;
    }


    private async void OnEnviarClicked(object sender, EventArgs e)
    {
        string email = EntryEmail.Text;

        // Aquí iría tu lógica para conectar con el API de correos
        await DisplayAlertAsync("Código Enviado",
            $"Si el correo {email} está registrado, recibirás las instrucciones en breve.",
            "OK");

        // Después de enviar, lo mandamos a la página de validación de código que ya creamos
        await Shell.Current.GoToAsync("//ResetPasswordPagina");
    }

    // Maneja el botón de cancelar
    private async void OnCancelarClicked(object sender, EventArgs e)
    {
        // Regresa a la página anterior (Login)
        await Navigation.PopAsync();
    }
}


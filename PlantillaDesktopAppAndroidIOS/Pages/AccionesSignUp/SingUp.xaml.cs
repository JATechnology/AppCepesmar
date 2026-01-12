using PlantillaDesktopAppAndroidIOS.Interfaces;
using System.Text.RegularExpressions;

namespace PlantillaDesktopAppAndroidIOS.Pages.AccionesSignUp;

public partial class SingUp : ContentPage , IPublicPage
{
	public SingUp()
	{
		InitializeComponent();
	}



    private async void OnConfirmarClicked(object sender, EventArgs e)
    {
        // Validación básica de campos vacíos
        if (string.IsNullOrWhiteSpace(EntryNombre.Text) || string.IsNullOrWhiteSpace(EntryEmail.Text))
        {
            await DisplayAlert("Error", "Por favor completa los campos obligatorios.", "OK");
            return;
        }

        // Validación de Email con Regex
        string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
        bool isEmailValid = Regex.IsMatch(EntryEmail.Text, emailPattern);

        if (!isEmailValid)
        {
            LabelErrorEmail.IsVisible = true;
            return;
        }

        LabelErrorEmail.IsVisible = false;

        // Aquí iría tu lógica para guardar los datos
        await DisplayAlert("Éxito", $"Bienvenido {EntryNombre.Text}, registro completado.", "OK");
        // await Shell.Current.GoToAsync("//public_main");

        // Llama a la ruta registrada "subAcciones"
        MainThread.BeginInvokeOnMainThread(async () =>
        {
            // Esperamos un momento a que el Shell esté listo en pantalla
            await Task.Delay(100);
            await Shell.Current.GoToAsync("//Cumplevista");
        });

    }

    private async void OnAvisoPrivacidadTapped(object sender, EventArgs e)
    {
        // Aquí podrías abrir un sitio web o navegar a otra página
        await DisplayAlert("Aviso de Privacidad", "Aquí va el texto legal de tu empresa...", "Entendido");
    }




    protected override bool OnBackButtonPressed()
    {
        // Como este código solo vive en MainPage, NO afectará a otras páginas.
        Dispatcher.Dispatch(async () =>
        {
            // Verificamos que el Shell aún exista para evitar el error de 'Object Disposed'
            if (Shell.Current != null)
            {
                bool answer = await Shell.Current.DisplayAlert("Confirmación", "¿Regresar al inicio?", "Sí", "No");
                if (answer)
                {
                    await Shell.Current.GoToAsync("//MainPage");
                }
            }
        });

        return true; // Siempre bloqueamos el cierre directo en esta página
    }

}
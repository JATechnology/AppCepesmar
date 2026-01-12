using PlantillaDesktopAppAndroidIOS.Interfaces;

namespace PlantillaDesktopAppAndroidIOS.Pages.AccionesSignUp;

public partial class BirthdayView : ContentPage, IPublicPage
{
	public BirthdayView()
	{
		InitializeComponent();

        // Establecer la fecha máxima permitida como hoy
        PickerFecha.MaximumDate = DateTime.Now;
    }

    private async void OnContinuarClicked(object sender, EventArgs e)
    {
        DateTime fechaSeleccionada = (DateTime)PickerFecha.Date;
        DateTime hoy = DateTime.Today;
        int edad = hoy.Year - fechaSeleccionada.Year;

        // Ajuste por si aún no ha pasado su cumpleaños este año
        if (fechaSeleccionada.Date > hoy.AddYears(-edad)) edad--;

        if (edad < 18)
        {
            await DisplayAlert("Validación", "Debes ser mayor de 18 años para registrarte.", "Entendido");
        }
        else
        {
            // Lógica para guardar y continuar
            await Shell.Current.GoToAsync("//Passvista");
        }
    }

    private async void OnSaltarClicked(object sender, EventArgs e)
    {
        bool confirm = await DisplayAlert("Saltar", "¿Seguro que quieres saltar este paso? No recibirás regalos de cumpleaños.", "Sí, saltar", "No");
        if (confirm)
        {
            await Shell.Current.GoToAsync("//Passvista");
        }
    }

    private async void OnAvisoTapped(object sender, EventArgs e)
    {
        await DisplayAlert("Privacidad", "Tus datos están protegidos por nuestra política de privacidad.", "Cerrar");
    }
}
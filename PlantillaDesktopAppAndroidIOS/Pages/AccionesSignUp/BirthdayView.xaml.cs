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

    // Evento al hacer clic en "Continuar"
    private async void OnContinuarClicked(object sender, EventArgs e)
    {
        // Validar la edad
        DateTime fechaSeleccionada = (DateTime)PickerFecha.Date;
        // Obtener la fecha actual
        DateTime hoy = DateTime.Today;
        // Calcular la edad
        int edad = hoy.Year - fechaSeleccionada.Year;

        // Ajuste por si aún no ha pasado su cumpleaños este año
        if (fechaSeleccionada.Date > hoy.AddYears(-edad)) edad--;

        // Verificar si es mayor de 18 años
        if (edad < 18)
        {
            // Mostrar mensaje de error
            await DisplayAlertAsync("Validación", "Debes ser mayor de 18 años para registrarte.", "Entendido");
        }
        else
        {

            App.RegistroActual.FechaNacimiento = PickerFecha.Date;
            // Lógica para guardar y continuar
            await Shell.Current.GoToAsync("//Passvista");
        }
    }

    private async void OnSaltarClicked(object sender, EventArgs e)
    {
        // Confirmar si el usuario quiere saltar este paso
        bool confirm = await DisplayAlertAsync("Saltar", "¿Seguro que quieres saltar este paso? No recibirás regalos de cumpleaños.", "Sí, saltar", "No");
        // Si confirma, navegar a la siguiente página
        if (confirm)
        {
            // Lógica para saltar y continuar
            await Shell.Current.GoToAsync("//Passvista");
        }
    }

    private async void OnAvisoTapped(object sender, EventArgs e)
    {
        // Mostrar el aviso de privacidad
        await DisplayAlertAsync("Privacidad", "Tus datos están protegidos por nuestra política de privacidad.", "Cerrar");
    }
}
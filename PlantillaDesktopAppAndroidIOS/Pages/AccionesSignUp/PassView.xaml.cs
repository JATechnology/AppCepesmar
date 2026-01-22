using PlantillaDesktopAppAndroidIOS.Interfaces;
using System.Text.RegularExpressions;

namespace PlantillaDesktopAppAndroidIOS.Pages.AccionesSignUp;

public partial class PassView : ContentPage, IPublicPage
{
	public PassView()
	{
		InitializeComponent();
	}
    // --- VISIBILIDAD (OJOS) ---
    // Alternar visibilidad de contraseña
    private void OnTogglePassClicked(object sender, EventArgs e)
    {
        // Cambiamos el estado de IsPassword y la imagen del botón
        EntryPass.IsPassword = !EntryPass.IsPassword;
        // Forzamos el cambio de imagen usando la clase ImageSource
        BtnTogglePass.Source = EntryPass.IsPassword ? "eye_closed.svg" : "eye_open.svg";
    }
    // Alternar visibilidad de confirmación de contraseña
    private void OnToggleConfirmClicked(object sender, EventArgs e)
    {
        // Cambiamos el estado de IsPassword y la imagen del botón
        EntryConfirmPass.IsPassword = !EntryConfirmPass.IsPassword;
        // Forzamos el cambio de imagen usando la clase ImageSource
        BtnToggleConfirm.Source = EntryConfirmPass.IsPassword ? "eye_closed.svg" : "eye_open.svg";
    }

    // --- VALIDACIÓN TIEMPO REAL ---
    // Validar cambios en la contraseña
    private void OnPassTextChanged(object sender, TextChangedEventArgs e)
    {
        // Obtener la contraseña actual
        string pass = e.NewTextValue ?? "";

        // Calcular puntos de fuerza
        bool has8Chars = pass.Length >= 8;
        // Al menos una mayúscula y un número
        bool hasUpperNum = Regex.IsMatch(pass, @"[A-Z]") && Regex.IsMatch(pass, @"[0-9]");
        // Al menos un carácter especial
        bool hasSpec = Regex.IsMatch(pass, @"[!@#$%^&*()_+=\[{\]};:<>|./?,-]");

        // Actualizar Checks visuales
        UpdateUIComponents(has8Chars, hasUpperNum, hasSpec, pass);
        //Referenciar validación general
        ValidarEstadoGeneral();
    }

    // Validar cambios en la confirmación de contraseña
    private void OnConfirmTextChanged(object sender, TextChangedEventArgs e)
    {
        // Referenciar validación general
        ValidarEstadoGeneral();
    }

    // --- ACTUALIZACIÓN DE COMPONENTES VISUALES ---
    private void UpdateUIComponents(bool len, bool upNum, bool spec, string pass)
    {
        // Actualizar iconos de checklist
        SetCheck(CheckLength, len);
        SetCheck(CheckUpper, upNum);
        SetCheck(CheckSpecial, spec);

        // Calcular progreso de la barra
        double progress = 0;
        if (len) progress += 0.34;
        if (upNum) progress += 0.33;
        if (spec) progress += 0.33;

        // Actualizar barra de progreso
        StrengthBar.Progress = progress;

        // Cambiar colores de la barra
        if (progress < 0.6) { StrengthBar.ProgressColor = Colors.Red; LblStrength.Text = "Débil"; }
        else if (progress < 0.9) { StrengthBar.ProgressColor = Colors.Orange; LblStrength.Text = "Media"; }
        else { StrengthBar.ProgressColor = Colors.Green; LblStrength.Text = "Fuerte"; }
    }

    // Actualizar icono de check
    private void SetCheck(Label lbl, bool valid)
    {
        // Cambiar texto y color según validez
        lbl.Text = valid ? "✓" : "✕";
        // Cambiar color según validez
        lbl.TextColor = valid ? Colors.Green : Colors.Red;
    }

    // --- VALIDACIÓN FINAL Y COINCIDENCIA ---
    private void ValidarEstadoGeneral()
    {
        // Obtener valores actuales
        string pass = EntryPass.Text ?? "";
        string confirm = EntryConfirmPass.Text ?? "";

        // Requisitos mínimos para habilitar
        bool fuerzaOk = pass.Length >= 8 && Regex.IsMatch(pass, @"[A-Z]") &&
                        Regex.IsMatch(pass, @"[0-9]") && Regex.IsMatch(pass, @"[!@#$%^&*]");

        // Verificar coincidencia
        bool coinciden = !string.IsNullOrEmpty(confirm) && pass == confirm;

        // Mostrar/Ocultar error de coincidencia
        LblMatchError.IsVisible = !string.IsNullOrEmpty(confirm) && !coinciden;

        // Activar/Desactivar Botón
        if (fuerzaOk && coinciden)
        {
            // Habilitar botón
            BtnFinalizar.IsEnabled = true;
            // Cambiar color a azul activo
            BtnFinalizar.BackgroundColor = Color.FromArgb("#79A6D2"); // Tu azul
        }
        else
        {
            // Deshabilitar botón
            BtnFinalizar.IsEnabled = false;
            // Cambiar color a gris inactivo
            BtnFinalizar.BackgroundColor = Colors.Gray;
        }
    }
    // cuando se toca el aviso de términos
    private async void OnAvisoTapped(object sender, EventArgs e)
    {
        // Aquí podrías abrir un PDF o una URL
        await Launcher.Default.OpenAsync("https://tusitio.com/terminos");
    }

    // Evento al hacer clic en el botón Finalizar
    private async void OnFinalizarClicked(object sender, EventArgs e)
    {
        // Aquí iría la lógica para pasar la información a la siguiente vista
        await DisplayAlertAsync("Super", "Has creado tu contraseña correctamente.", "Siguiente");
        App.RegistroActual.pass = EntryPass.Text;
        // Navegar a la página de Términos y Condiciones
        await Shell.Current.GoToAsync("//TermsPagina");
    }
}
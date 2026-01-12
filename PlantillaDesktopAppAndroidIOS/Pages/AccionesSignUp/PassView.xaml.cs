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
    private void OnTogglePassClicked(object sender, EventArgs e)
    {
        EntryPass.IsPassword = !EntryPass.IsPassword;
        BtnTogglePass.Source = EntryPass.IsPassword ? "eye_closed.svg" : "eye_open.svg";
    }

    private void OnToggleConfirmClicked(object sender, EventArgs e)
    {
        EntryConfirmPass.IsPassword = !EntryConfirmPass.IsPassword;
        // Forzamos el cambio de imagen usando la clase ImageSource
        BtnToggleConfirm.Source = EntryConfirmPass.IsPassword ? "eye_closed.svg" : "eye_open.svg";
    }

    // --- VALIDACIÓN TIEMPO REAL ---
    private void OnPassTextChanged(object sender, TextChangedEventArgs e)
    {
        string pass = e.NewTextValue ?? "";

        // Calcular puntos de fuerza
        bool has8Chars = pass.Length >= 8;
        bool hasUpperNum = Regex.IsMatch(pass, @"[A-Z]") && Regex.IsMatch(pass, @"[0-9]");
        bool hasSpec = Regex.IsMatch(pass, @"[!@#$%^&*()_+=\[{\]};:<>|./?,-]");

        // Actualizar Checks visuales
        UpdateUIComponents(has8Chars, hasUpperNum, hasSpec, pass);
        ValidarEstadoGeneral();
    }

    private void OnConfirmTextChanged(object sender, TextChangedEventArgs e)
    {
        ValidarEstadoGeneral();
    }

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

        StrengthBar.Progress = progress;

        // Cambiar colores de la barra
        if (progress < 0.6) { StrengthBar.ProgressColor = Colors.Red; LblStrength.Text = "Débil"; }
        else if (progress < 0.9) { StrengthBar.ProgressColor = Colors.Orange; LblStrength.Text = "Media"; }
        else { StrengthBar.ProgressColor = Colors.Green; LblStrength.Text = "Fuerte"; }
    }

    private void SetCheck(Label lbl, bool valid)
    {
        lbl.Text = valid ? "✓" : "✕";
        lbl.TextColor = valid ? Colors.Green : Colors.Red;
    }

    // --- VALIDACIÓN FINAL Y COINCIDENCIA ---
    private void ValidarEstadoGeneral()
    {
        string pass = EntryPass.Text ?? "";
        string confirm = EntryConfirmPass.Text ?? "";

        // Requisitos mínimos para habilitar
        bool fuerzaOk = pass.Length >= 8 && Regex.IsMatch(pass, @"[A-Z]") &&
                        Regex.IsMatch(pass, @"[0-9]") && Regex.IsMatch(pass, @"[!@#$%^&*]");

        bool coinciden = !string.IsNullOrEmpty(confirm) && pass == confirm;

        // Mostrar/Ocultar error de coincidencia
        LblMatchError.IsVisible = !string.IsNullOrEmpty(confirm) && !coinciden;

        // Activar/Desactivar Botón
        if (fuerzaOk && coinciden)
        {
            BtnFinalizar.IsEnabled = true;
            BtnFinalizar.BackgroundColor = Color.FromArgb("#79A6D2"); // Tu azul
        }
        else
        {
            BtnFinalizar.IsEnabled = false;
            BtnFinalizar.BackgroundColor = Colors.Gray;
        }
    }

   


    private async void OnFinalizarClicked(object sender, EventArgs e)
    {

        await DisplayAlert("Éxito", "Tu cuenta ha sido protegida correctamente.", "Finalizar");
        await Shell.Current.GoToAsync("//TermsPagina");
    }
}
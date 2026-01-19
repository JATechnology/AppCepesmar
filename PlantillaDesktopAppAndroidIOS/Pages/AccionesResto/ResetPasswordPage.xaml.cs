using Microsoft.Maui.Controls;
using PlantillaDesktopAppAndroidIOS.Interfaces;
using System.Text.RegularExpressions;

namespace PlantillaDesktopAppAndroidIOS.Pages.AccionesResto;

public partial class ResetPasswordPage : ContentPage, IPublicPage
{
    // Lógica del temporizador
    private int _secondsLeft = 30;
    // Estado del temporizador
    private bool _timerRunning = false;
    // Código correcto simulado
    private const string CodigoCorrecto = "123456"; // Simulación
    // Lista de contraseñas prohibidas
    private readonly string[] ContrasenasProhibidas = { "Password123*", "12345678a*", "Admin123*", "Mypassword1*" };

    //Constructor
    public ResetPasswordPage()
	{
		InitializeComponent();
        // Iniciar el temporizador al cargar la página
        StartTimer();
    }


    // 4. Validación de Contraseña Común
    private bool EsContrasenaComun(string pw)
    {
        // Comparamos ignorando mayúsculas/minúsculas
        return ContrasenasProhibidas.Any(c => c.Equals(pw, StringComparison.OrdinalIgnoreCase));
    }

    // 1. Validación del Código
    private void OnCodeTextChanged(object sender, TextChangedEventArgs e)
    {
        // Comparar con el código correcto
        if (e.NewTextValue == CodigoCorrecto)
        {
            // Mostrar sección de nueva contraseña
            SectionNewPassword.IsVisible = true;
            BtnGuardar.IsVisible = true;
            LblCodeError.IsVisible = false;
        }
        else if (e.NewTextValue.Length >= 6)
        {
            // Código incorrecto
            LblCodeError.IsVisible = true;
        }
    }

    // 2. Validación de Contraseña Compleja
    private bool ValidarPassword(string password)
    {
        // 8 caracteres, 1 Mayúscula, 1 Número, 1 Carácter Especial
        var regex = new Regex(@"^(?=.*[A-Z])(?=.*\d)(?=.*[@$!#%*?&])[A-Za-z\d@$!#%*?&]{8,}$");
        //retorno de la validación
        return regex.IsMatch(password);
    }

    // 3. Lógica del Timer de Reenvío
    private async void StartTimer()
    {
        // Evitar múltiples timers simultáneos
        _secondsLeft = 30;
        // Desactivar botón mientras corre el temporizador
        BtnResend.IsEnabled = false;
        // Estado del temporizador
        _timerRunning = true;


        // Cuenta regresiva
        while (_secondsLeft > 0)
        {
            LblTimer.Text = $"Disponible en {_secondsLeft}s";
            await Task.Delay(1000);
            _secondsLeft--;
        }
        // Reiniciar estado
        LblTimer.Text = "";
        // Rehabilitar botón
        BtnResend.IsEnabled = true;
        // Estado del temporizador
        _timerRunning = false;
    }

    // Evento del botón de reenvío
    private void OnResendClicked(object sender, EventArgs e)
    {
        // Aquí llamarías a tu servicio de correo
        StartTimer();
    }

    // 5. Validación en Tiempo Real de la Contraseña
    private void OnPasswordChanged(object sender, TextChangedEventArgs e)
    {
        // Obtener las contraseñas ingresadas
        string pass1 = EntryNewPass.Text ?? "";
        string pass2 = EntryConfirmPass.Text ?? "";

        // Validaciones
        bool esSegura = CalcularFuerza(pass1) == 3;
        bool esComun = EsContrasenaComun(pass1); // Nueva validación

        // Verificar si coinciden
        bool coinciden = !string.IsNullOrEmpty(pass1) && pass1 == pass2;
        // Actualizar barra de fuerza
        int score = CalcularFuerza(pass1);
        // Llamada al método para actualizar la barra
        ActualizarBarraFuerza(score);

        // Lógica para activar/desactivar el botón Guardar
        if (esSegura && coinciden && !esComun)
        {
            // Estado: TODO CORRECTO
            BtnGuardar.IsEnabled = true;
            BtnGuardar.Opacity = 1.0;

            // Ocultamos el mensaje de error
            LblPassError.IsVisible = false;
            LblPassSuccess.IsVisible = true; // Mostramos el mensaje de éxito
        }
        else
        {
            // Estado: FALTAN REQUISITOS O NO COINCIDEN
            BtnGuardar.IsEnabled = false;
            BtnGuardar.Opacity = 0.5;

            LblPassSuccess.IsVisible = false; // Ocultamos el mensaje de éxito
            LblPassError.IsVisible = true;

            // Mensajes de error específicos
            if (!coinciden && !string.IsNullOrEmpty(pass2)) { 
                // Asignar mensaje de error
                LblPassError.Text = "Las contraseñas no coinciden.";
            }
            else if (!esSegura && !string.IsNullOrEmpty(pass1)) { 
                LblPassError.Text = "La contraseña debe ser más fuerte.";
            }
            else {
                // Contraseña común
                LblPassError.IsVisible = false;
            }
        }
    }



private void ActualizarBarraFuerza(int score)
    {
        // Colores predefinidos
        Color grisClaro = Color.FromArgb("#E0E0E0");
        Color rojo = Colors.Red;
        Color naranja = Colors.Orange;
        Color verde = Colors.Green;

        // Resetear todas las barras a gris antes de pintar
        StrengthBar1.Color = StrengthBar2.Color = StrengthBar3.Color = grisClaro;

        // Actualizar según el score
        switch (score)
        {
            case 0:
                // No cumple ningún requisito
                LblStrengthText.Text = "Seguridad: Muy débil";
                LblStrengthText.TextColor = Colors.Gray;
                break;

            case 1: // Solo cumple un requisito (ej. longitud)
                StrengthBar1.Color = rojo;
                LblStrengthText.Text = "Seguridad: Débil";
                LblStrengthText.TextColor = rojo;
                break;

            case 2: // Cumple dos requisitos
                StrengthBar1.Color = StrengthBar2.Color = naranja;
                LblStrengthText.Text = "Seguridad: Media";
                LblStrengthText.TextColor = naranja;
                break;

            case 3: // Cumple TODOS los requisitos (8+ car, Mayus, Num, Especial)
                StrengthBar1.Color = StrengthBar2.Color = StrengthBar3.Color = verde;
                LblStrengthText.Text = "Seguridad: ¡Excelente!";
                LblStrengthText.TextColor = verde;
                break;
        }
    }


    private void OnTogglePasswordClicked(object sender, EventArgs e)
    {
        // Obtener el botón y su parámetro
        var button = sender as ImageButton;
        // Obtener el parámetro (new o confirm)
        string parameter = button.CommandParameter.ToString();

        // Determinar qué campo estamos afectando
        Entry targetEntry = (parameter == "new") ? EntryNewPass : EntryConfirmPass;

        // Cambiar visibilidad
        targetEntry.IsPassword = !targetEntry.IsPassword;

        // Cambiar icono
        button.Source = targetEntry.IsPassword ? "eye_closed.svg" : "eye_open.svg";
    }

    // Método para calcular la fuerza de la contraseña
    //<summary>
    //<param name="pw">Contraseña a evaluar</param>
    //</summary>
    private int CalcularFuerza(string pw)
    {
        // Validar entrada
        if (string.IsNullOrEmpty(pw)) return 0;

        int score = 0;
        // Requisito 1: Longitud mínima 8
       

        // Requisito 2: Al menos una mayúscula y un número
        if (Regex.IsMatch(pw, @"[A-Z]") && Regex.IsMatch(pw, @"\d")) score++;

        // Requisito 3: Carácter especial
        if (Regex.IsMatch(pw, @"[@$!%#*?&%]")) score++;

        // Requisito 4: Longitud mínima 8
        if (pw.Length >= 8) score++;

        // Retornar el score total
        return score;
    }
    private void LimpiarCampos()
    {
        // Borrar texto de los campos
        EntryNewPass.Text = string.Empty;
        EntryConfirmPass.Text = string.Empty;
        EntryCode.Text = string.Empty;

        // Resetear indicadores visuales
        ActualizarBarraFuerza(0);
        LblPassSuccess.IsVisible = false;
        LblPassError.IsVisible = false;

        // Opcional: Ocultar de nuevo la sección de password
        SectionNewPassword.IsVisible = false;
    }

    // Evento del botón Guardar
    private async void OnGuardarClicked(object sender, EventArgs e)
    {
        // 1. Validar código 
        if (!ValidarPassword(EntryNewPass.Text))
        {
            // 2. Validar contraseña compleja
            LblPassError.Text = "La contraseña debe tener 8 caracteres, una mayúscula, un número y un carácter especial.";
            return;
        }
        // 3. Limpieza de seguridad
        LimpiarCampos();
        // 4. Validar contraseña coinciden
        if (EntryNewPass.Text != EntryConfirmPass.Text)
        {
            // 4. Validar que coincidan
            LblPassError.Text = "Las contraseñas no coinciden.";
            return;
        }
        // Simular actualización de contraseña
        await DisplayAlertAsync("Éxito", "Tu contraseña ha sido actualizada", "OK");
        // Navegar a la página de éxito
        await Shell.Current.GoToAsync("//SuccessPagina");
    }

    // Evento del botón Cancelar
    private async void OnCancelarClicked(object sender, EventArgs e)
    {
        // Navegar hacia atrás
        await Navigation.PopAsync();
    }



    //private void ValidarEstadoBoton()
    //{
    //    string pass1 = EntryNewPass.Text ?? "";
    //    string pass2 = EntryConfirmPass.Text ?? "";

    //    // Condición 1: Que la contraseña principal cumpla el Score 3 (Máxima seguridad)
    //    bool esSegura = CalcularFuerza(pass1) == 3;

    //    // Condición 2: Que coincidan y que la segunda no esté vacía
    //    bool coinciden = !string.IsNullOrEmpty(pass2) && pass1 == pass2;

    //    // Acción: Activar o desactivar el botón
    //    if (esSegura && coinciden)
    //    {
    //        BtnGuardar.IsEnabled = true;
    //        BtnGuardar.Opacity = 1.0;
    //        LblPassError.Text = ""; // Todo bien
    //    }
    //    else
    //    {
    //        BtnGuardar.IsEnabled = false;
    //        BtnGuardar.Opacity = 0.5;

    //        // Ayuda visual al usuario para saber qué falta
    //        if (!esSegura && !string.IsNullOrEmpty(pass1))
    //        {
    //            LblPassError.Text = "La contraseña no cumple con los requisitos de seguridad.";
    //        }
    //        else if (!coinciden && !string.IsNullOrEmpty(pass2))
    //        {
    //            LblPassError.Text = "Las contraseñas no coinciden.";
    //        }
    //        else
    //        {
    //            LblPassError.Text = "";
    //        }
    //    }
    //}
}
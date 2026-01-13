using PlantillaDesktopAppAndroidIOS.Interfaces;

namespace PlantillaDesktopAppAndroidIOS.Pages.AccionesResto;

public partial class SuccessPage : ContentPage, IPublicPage
{

    private Random _random = new Random();
    private Color[] _colors = { Colors.Red, Colors.Blue, Colors.Yellow, Colors.Green, Colors.Orange, Colors.Purple, Colors.Pink };
    public SuccessPage()
	{
		InitializeComponent();
	}
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        // Lanzamos el confeti al entrar a la página
        await LanzarConfeti(30);
    }

    private async Task LanzarConfeti(int cantidad)
    {
        var tareas = new List<Task>();

        for (int i = 0; i < cantidad; i++)
        {
            // Crear una pieza de confeti
            var confetti = new BoxView
            {
                Color = _colors[_random.Next(_colors.Length)],
                WidthRequest = 10,
                HeightRequest = 10,
                CornerRadius = 2,
                Rotation = _random.Next(0, 360)
            };

            // Posición inicial aleatoria en la parte superior
            double startX = _random.NextDouble() * DeviceDisplay.MainDisplayInfo.Width / DeviceDisplay.MainDisplayInfo.Density;
            AbsoluteLayout.SetLayoutBounds(confetti, new Rect(startX, -20, 10, 10));
            ConfettiContainer.Children.Add(confetti);

            // Añadir animación de caída
            tareas.Add(AnimarConfeti(confetti));
        }

        await Task.WhenAll(tareas);
    }

    private async Task AnimarConfeti(BoxView piece)
    {
        // Movimiento hacia abajo con un poco de "viento" lateral
        double destinationY = Height + 50;
        double destinationX = piece.TranslationX + _random.Next(-50, 50);
        uint duration = (uint)_random.Next(2000, 4000);

        // Animación de rotación y caída simultánea
        _ = piece.RotateTo(_random.Next(720, 1440), duration);
        await piece.TranslateTo(destinationX, destinationY, duration, Easing.SinIn);

        // Limpiar memoria quitando la pieza al terminar
        ConfettiContainer.Children.Remove(piece);
    }

    // Bloqueamos el botón de atrás físico (Android)
    protected override bool OnBackButtonPressed() => true;

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        // Navegación limpia hacia el Login
        // Eliminamos toda la pila de registro y enviamos al Home principal.
        Application.Current.MainPage = new AppShell();
    }
}
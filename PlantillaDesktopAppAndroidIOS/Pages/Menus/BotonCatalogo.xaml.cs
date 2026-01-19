namespace PlantillaDesktopAppAndroidIOS.Pages.Menus;

public partial class BotonCatalogo : ContentView
{
	public BotonCatalogo()
	{
		InitializeComponent();
    }
    
    // Propiedad para el Texto
    public static readonly BindableProperty TextoProperty =
        BindableProperty.Create(nameof(Texto), typeof(string), typeof(BotonCatalogo), string.Empty);

    // Propiedad para el Icono
    public static readonly BindableProperty IconoProperty =
        BindableProperty.Create(nameof(Icono), typeof(string), typeof(BotonCatalogo), string.Empty);
    // Getters y Setters para las propiedades
    public string Texto
    {
        get => (string)GetValue(TextoProperty);
        set => SetValue(TextoProperty, value);
    }
    // Getters y Setters para las propiedades
    public string Icono
    {
        get => (string)GetValue(IconoProperty);
        set => SetValue(IconoProperty, value);
    }

    // Manejador del evento Clicked del botón
    private void OnClicked(object sender, EventArgs e)
    {
        // Aquí puedes disparar un evento o realizar una navegación
        // Por ahora, imprimiremos en consola qué botón se presionó
        System.Diagnostics.Debug.WriteLine($"Botón presionado: {Texto}");
    }
}
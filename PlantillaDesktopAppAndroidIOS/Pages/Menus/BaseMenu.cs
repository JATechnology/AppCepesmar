using Microsoft.Maui.Controls;
using PlantillaDesktopAppAndroidIOS.Service;



namespace PlantillaDesktopAppAndroidIOS.Pages.Menus
{
    public class BaseMenu : ContentPage
    {
        // Servicio de categorías
        private CategoriaService _categoria;
        public BaseMenu()
        {
            // 1. Forzar que el NavBar sea visible para que TitleView tenga espacio
            Shell.SetNavBarIsVisible(this, true);

            // 2. Usar la propiedad específica de Shell para el encabezado
            Shell.SetTitleView(this, CrearToolbar());

            // 3. Deshabilitar el Flyout (menú lateral nativo) en esta página 
            // para que no choque con tu menú sandwich
            Shell.SetFlyoutBehavior(this, FlyoutBehavior.Disabled);
        }

        private View CrearToolbar()
        {
            // Grid Principal en un grid de 4 columnas
            var grid = new Grid
            {
                // Padding superior para evitar choque con el notch
                Padding = new Thickness(20, 8, 20, 0),
                ColumnDefinitions =
        {
            new ColumnDefinition(GridLength.Auto), // Contenedor Campana + Badge
            new ColumnDefinition(GridLength.Auto), // Título
            new ColumnDefinition(GridLength.Star), // Espacio flexible
            new ColumnDefinition(GridLength.Auto)  // Sandwich
        },
                // Definimos altura fija para el toolbar
                HeightRequest = 60,
                ColumnSpacing = 12
            };

            // --- 1. CONTENEDOR CAMPANA CON BADGE ---
            var bellContainer = new Grid();

            // Botón de la campana
            var bellBtn = new ImageButton
            {
                Source = "bell.png",
                HeightRequest = 24,
                WidthRequest = 24,
                VerticalOptions = LayoutOptions.Center
            };

            // El punto rojo (Badge)
            var badge = new Border
            {
                // asignamos propiedades para que se vea como un punto rojo
                BackgroundColor = Colors.Red,
                HeightRequest = 10,
                WidthRequest = 10,
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.End,
                Margin = new Thickness(0, 2, 2, 0), // Ajuste fino para que flote sobre la campana
                StrokeShape = new Microsoft.Maui.Controls.Shapes.Ellipse(), // Lo hace circular
                IsVisible = true // Puedes ligar esto a una variable (ej. hayNotificaciones)
            };
            // Agregamos ambos al contenedor
            bellContainer.Add(bellBtn);
            bellContainer.Add(badge);

            // Evento de clic (lo ponemos al contenedor o al botón)
            bellBtn.Clicked += async (s, e) => {
               
                                         // En lugar de Flyout que da error, usamos un menú de acción rápido y nativo
                string action = await DisplayActionSheetAsync("Notificaciones Recientes", "Cerrar", null,
                    "🔔 Nueva promoción disponible",
                    "🔔 Tu pedido ha sido enviado"
                    , "🔔 Promo nueva");

                // Al abrir las notificaciones, ocultamos el badge
                if (action != "Cerrar" && action != null)
                {
                    badge.IsVisible = false; // Ocultamos el punto al revisar
                }
                //   await Navigation.PushAsync(new NotificacionesPage());
            };

            // --- 2. TÍTULO ---
            var titleLabel = new Label
            {
                // Asignamos propiedades visuales
                VerticalOptions = LayoutOptions.Center,
                FontAttributes = FontAttributes.Bold,
                FontSize = 18,
                TextColor = Colors.Black
            };
            // Ligamos el texto del título a la propiedad Title de la página
            titleLabel.SetBinding(Label.TextProperty, new Binding(nameof(Title), source: this));

            // --- 3. MENU SANDWICH ---
            var menuBtn = new ImageButton
            {
                Source = "menu_sandwich.png",
                HeightRequest = 24,
                WidthRequest = 24,
                VerticalOptions = LayoutOptions.Center
            };

            // Evento de clic
            menuBtn.Clicked += async (s, e) =>
            {
                // Mostramos un ActionSheet como menú rápido
                string action = await DisplayActionSheetAsync("Menú", "Cancelar", null, "👤 Mi Cuenta", "🚪 Cerrar Sesión");
                if (action == "👤 Mi Cuenta"){
                  //  await Navigation.PushAsync(new Pages.CuentaPage());
                }else if (action == "🚪 Cerrar Sesión")
                {
                    // Llamamos al método de cierre de sesión
                    OnLogout();
                }
            };

            // Agregamos al Grid Principal
            grid.Add(bellContainer, 0);
            grid.Add(titleLabel, 1);
            grid.Add(menuBtn, 3);

            // 4. Devolvemos el Grid completo
            return grid;
        }
        // Método para manejar el cierre de sesión
        private async void OnLogout()
        {
            // Confirmamos la acción con el usuario
            bool confirm = await DisplayAlertAsync("Salir", "¿Cerrar sesión?", "Sí", "No");
            if (confirm) {
                // Aquí iría la lógica para cerrar sesión, limpiar datos, etc.
                Application.Current.MainPage = new MainPage(_categoria);

            }
        }



    }
}
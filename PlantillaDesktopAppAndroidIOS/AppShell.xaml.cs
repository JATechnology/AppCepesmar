using PlantillaDesktopAppAndroidIOS.Interfaces;
using PlantillaDesktopAppAndroidIOS.Pages;
using PlantillaDesktopAppAndroidIOS.Pages.Funcionalidad;

namespace PlantillaDesktopAppAndroidIOS
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();



            // 💡 registro de rutas para la navegación
            Routing.RegisterRoute(
             "subAcciones",
             typeof(Pages.Funcionalidad.SubAcciones)
         );
         //   // 💡 VERIFICAR: Asegúrate de que "subAcciones" sea la clave y que SubAcciones sea el Tipo.
         //   Routing.RegisterRoute(
         //    "MenuPrincipal",
         //    typeof(Pages.MenuPrincipal)
         //);
            //// Registramos las páginas que no están en la barra de navegación principal
            //Routing.RegisterRoute("NotificacionesPage", typeof(Pages.NotificacionesPage));
            //Routing.RegisterRoute("DetalleCategoriaPage", typeof(Pages.DetalleCategoriaPage));
            //Routing.RegisterRoute("PromocionesPage", typeof(Pages.PromocionesPage));










        }

        protected override void OnNavigating(ShellNavigatingEventArgs args)
        {
            base.OnNavigating(args);

            // Si el usuario intenta ir atrás (Pop)
            if (args.Source == ShellNavigationSource.Pop)
            {
                // EL FILTRO: ¿La página actual es una vista pública?
                if (Shell.Current.CurrentPage is IPublicPage)
                {
                    // Cancelamos la navegación automática para que no se cierre la app
                    args.Cancel();

                    // Lanzamos la alerta de forma segura
                    Dispatcher.Dispatch(async () =>
                    {
                        // Preguntamos al usuario si desea regresar al inicio
                        bool answer = await DisplayAlertAsync("Confirmación", "¿Deseas regresar al inicio?", "Sí", "No");
                        if (answer)
                        {
                            // Regresamos al login de forma absoluta
                            await Shell.Current.GoToAsync("//MainPage");
                        }
                    });
                }
                // Si no es IPublicPage, el código no hace nada y el botón atrás funciona normal
            }
        }
    }

    }


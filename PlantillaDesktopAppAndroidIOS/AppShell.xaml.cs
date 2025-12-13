using PlantillaDesktopAppAndroidIOS.Pages;
using PlantillaDesktopAppAndroidIOS.Pages.Funcionalidad;

namespace PlantillaDesktopAppAndroidIOS
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            // 💡 VERIFICAR: Asegúrate de que "subAcciones" sea la clave y que SubAcciones sea el Tipo.
            Routing.RegisterRoute(
             "subAcciones",
             typeof(Pages.Funcionalidad.SubAcciones)
         );


        }
    }
}

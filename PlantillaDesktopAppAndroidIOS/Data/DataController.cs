using System;
using System.Collections.Generic;
using System.Text;

namespace PlantillaDesktopAppAndroidIOS.Data
{
    internal class DataController
    {



        // Modelo que se recibe de la API si el login es exitoso
        public class UsuarioAutenticado
        {
            public bool Exito { get; set; }
            public int IdUsuario { get; set; }
            public string Token { get; set; } // Clave para futuras llamadas API
            public string Mensaje { get; set; } // Mensaje de éxito o error
        }

      
    }
}

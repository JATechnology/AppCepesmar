using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace PlantillaDesktopAppAndroidIOS.Model
{

    // Modelo para manejar respuestas HTTP genéricas
    public class HttpResponse
    {
        public string Content { get; set; }
        public HttpStatusCode HttpStatusCode { get; set; }
    }

    // Modelo para manejar respuestas específicas de la API
    public class repuestalog
    {
        public string respuesta { get; set; }
    }
}

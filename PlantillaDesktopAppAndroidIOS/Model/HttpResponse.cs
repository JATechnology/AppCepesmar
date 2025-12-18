using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace PlantillaDesktopAppAndroidIOS.Model
{
    public class HttpResponse
    {
        public string Content { get; set; }
        public HttpStatusCode HttpStatusCode { get; set; }
    }

    public class repuestalog
    {
        public string respuesta { get; set; }
    }
}

using PlantillaDesktopAppAndroidIOS.Service;
using System;
using System.Collections.Generic;
using System.Text;
using static PlantillaDesktopAppAndroidIOS.Data.DataController;

namespace PlantillaDesktopAppAndroidIOS.Data
{
    public class PressRepository
    {


        // Servicios web de obtencion de datos directamente de la API
        private readonly WebServices _webServices;
        private readonly HttpClient _httpClient;
        public PressRepository()
        {
           
           _webServices = new WebServices();
        }

        // Validar usuario y contraseña desde la API
        public string Getosd(string usuario, string contra)
        {

            // Construir la URL con los parámetros de usuario y contraseña
            string url = "?user=" + usuario + "&pass=" + contra;
            // Realizar la solicitud GET a la API
            var response = _webServices.Get(ValuesServices.ApiUrlAnd + url);
            // Devolver el contenido de la respuesta como cadena
            string msg = response.Content; 
            return msg;
        }

        // Obtener imágenes desde la API según el destino proporcionado en la API
        public List<Cat_Imagenes> getImages(string destino)
        {
            // Construir la URL con el parámetro de destino
            string url = "getImages?destino=" + destino ;
            // Realizar la solicitud GET a la API
            var response = _webServices.Get(ValuesServices.ApiUrlAnd + url);
            // Deserializar el contenido de la respuesta en una lista de Cat_Imagenes y devolverla
            return Newtonsoft.Json.JsonConvert.DeserializeObject<List<Cat_Imagenes>>(response.Content);
        }



        // Listar categorías desde la API
        public List<Cat_Categorias> ListarCategoria()
        {
            // Construir la URL para listar categorías
            string url = "ListarCategoria";
            // Realizar la solicitud GET a la API
            var response = _webServices.Get(ValuesServices.ApiUrlAnd + url);
            // Deserializar el contenido de la respuesta en una lista de Cat_Categorias y devolverla
            return Newtonsoft.Json.JsonConvert.DeserializeObject<List<Cat_Categorias>>(response.Content);
        }


    }
}

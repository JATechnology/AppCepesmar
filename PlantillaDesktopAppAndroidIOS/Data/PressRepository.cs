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
        public PressRepository()
        {
           
           _webServices = new WebServices();
        }

        /*------------------------------------------Fuera de ingreso de APP---------------------------------------------------------*/

        // Validar usuario y contraseña desde la API
        public string Getosd(string usuario, string contra)
        {

            // Construir la URL con los parámetros de usuario y contraseña
            string url = "?user=" + usuario + "&pass=" + contra;
            // Realizar la solicitud GET a la API
           // var response = _webServices.Get(ValuesServices.ApiUrlAnd + url);
            var response = _webServices.Get(ValuesServices.ApiUrl + url);
            // Devolver el contenido de la respuesta como cadena
            string msg = response.Content; 
            return msg;
        }

     


        // Obtención de token de registro desde la API según el correo proporcionado en la API
        public List<sp_GenerarTokenRegistro_Result> Tokenizar(string correo)
        {
            // Construir la URL con el parámetro de destino
            string url = "Tokenizar?correo=" + correo;
            // Realizar la solicitud GET a la API
            //var response = _webServices.Get(ValuesServices.ApiUrlAnd + url);
            var response = _webServices.Get(ValuesServices.ApiUrl + url);
            // Deserializar el contenido de la respuesta en una lista de Cat_Imagenes y devolverla
            return Newtonsoft.Json.JsonConvert.DeserializeObject<List<sp_GenerarTokenRegistro_Result>>(response.Content);
        }


        // Validación de token de registro desde la API según el token proporcionado en la API
        public List<sp_ValidarToken_Result> DesTokenizar(string token)
        {
            // Construir la URL con el parámetro de destino
            string url = "DesTokenizar?token=" + token;
            // Realizar la solicitud GET a la API
           // var response = _webServices.Get(ValuesServices.ApiUrlAnd + url);
            var response = _webServices.Get(ValuesServices.ApiUrl + url);
            // Deserializar el contenido de la respuesta en una lista de Cat_Imagenes y devolverla
            return Newtonsoft.Json.JsonConvert.DeserializeObject<List<sp_ValidarToken_Result>>(response.Content);
        }


        // Validación de token de registro desde la API según el token proporcionado en la API
        public string RegistroUsuario(string Ubicacion, string Nombre, string Apellidos, string Correo, string Telefono, string CodigoPromo, DateTime? fechaNacimiento, bool TerminosCondiciones, bool UsuarioValidado, string contrasena)
        {
            // Construir la URL con el parámetro de destino
            string url = "RegistroUsuario?" +
                "Ubicacion=" + Ubicacion +
                "&Nombre=" + Nombre +
                "&Apellidos=" + Apellidos +
                "&Correo=" + Correo +
                "&Telefono=" + Telefono +
                "&CodigoPromo=" + CodigoPromo +
                "&fechaNacimiento=" + fechaNacimiento +
                "&TerminosCondiciones=" + TerminosCondiciones +
                "&UsuarioValidado=" + UsuarioValidado +
                "&contrasena=" + contrasena;
            // Realizar la solicitud GET a la API
           // var response = _webServices.Get(ValuesServices.ApiUrlAnd + url);
            var response = _webServices.Get(ValuesServices.ApiUrl + url);
            // Devolver el contenido de la respuesta como cadena
            string msg = response.Content;
            return msg;
        }







        /*---------------------------------------------Dentro de la APP------------------------------------------------------*/

        // Listar categorías desde la API
        public List<Cat_Categorias> ListarCategoria()
        {
            // Construir la URL para listar categorías
            string url = "ListarCategoria";
            // Realizar la solicitud GET a la API
            //var response = _webServices.Get(ValuesServices.ApiUrlAnd + url);
            var response = _webServices.Get(ValuesServices.ApiUrl + url);
            // Deserializar el contenido de la respuesta en una lista de Cat_Categorias y devolverla
            return Newtonsoft.Json.JsonConvert.DeserializeObject<List<Cat_Categorias>>(response.Content);
        }


        // Obtener imágenes desde la API según el destino proporcionado en la API
        public List<Cat_Imagenes> getImages(string destino)
        {
            // Construir la URL con el parámetro de destino
            string url = "getImages?destino=" + destino;
            // Realizar la solicitud GET a la API
            //var response = _webServices.Get(ValuesServices.ApiUrlAnd + url);
            var response = _webServices.Get(ValuesServices.ApiUrl + url);
            // Deserializar el contenido de la respuesta en una lista de Cat_Imagenes y devolverla
            return Newtonsoft.Json.JsonConvert.DeserializeObject<List<Cat_Imagenes>>(response.Content);
        }


    }
}

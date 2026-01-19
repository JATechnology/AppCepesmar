using PlantillaDesktopAppAndroidIOS.Service;
using System;
using System.Collections.Generic;
using System.Text;
using static PlantillaDesktopAppAndroidIOS.Data.DataController;

namespace PlantillaDesktopAppAndroidIOS.Data
{
    public class PressRepository
    {

        private readonly WebServices _webServices;
        private readonly HttpClient _httpClient;
        public PressRepository()
        {
           
           _webServices = new WebServices();
        }

        public string Getosd(string usuario, string contra)
        {
            

            string url = "?user=" + usuario + "&pass=" + contra;
            var response = _webServices.Get(ValuesServices.ApiUrlAnd + url);
            string msg = response.Content; 
            return msg;
        }


        public List<Cat_Imagenes> getImages(string destino)
        {
            string url = "getImages?destino=" + destino ;
            var response = _webServices.Get(ValuesServices.ApiUrl + url);
            return Newtonsoft.Json.JsonConvert.DeserializeObject<List<Cat_Imagenes>>(response.Content);
        }




        public List<Cat_Categorias> ListarCategoria()
        {
            string url = "ListarCategoria";
            var response = _webServices.Get(ValuesServices.ApiUrl + url);
            return Newtonsoft.Json.JsonConvert.DeserializeObject<List<Cat_Categorias>>(response.Content);
        }


    }
}

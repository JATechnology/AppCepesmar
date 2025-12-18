using PlantillaDesktopAppAndroidIOS.Service;
using System;
using System.Collections.Generic;
using System.Text;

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



    }
}

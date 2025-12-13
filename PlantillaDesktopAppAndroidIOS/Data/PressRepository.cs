using PlantillaDesktopAppAndroidIOS.Service;
using System;
using System.Collections.Generic;
using System.Text;

namespace PlantillaDesktopAppAndroidIOS.Data
{
    public class PressRepository
    {

        private readonly WebServices _webServices;

        public PressRepository()
        {
            _webServices = new WebServices();
        }

        public string Get(string usuario, string contra)
        {
            string url = "?user=" + usuario + "&pass=" + contra;
            var response = _webServices.Get(ValuesServices.ApiUrl + url);
            string msg = response.Content;
            return msg;
        }



    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace PlantillaDesktopAppAndroidIOS.Service
{
    public class ValuesServices
    {
        // public static readonly string ImagesBaseURL = "http://mirepogavilanch2.azurewebsites.net/images/";
        //public static readonly string ApiUrl = "https://localhost:44379/CuarentenaAPI/API/Values/";
        public static readonly string ApiUrl = "https://localhost:44344/api/Values/";
        public static readonly string ApiUrlAnd = "http://192.168.1.5/Examplalogin/api/Values/";




        public static readonly string DbName = "notiXamarinDb.db";
        public static string GetDbPath()
        {
            string folder = System.Environment.GetFolderPath(System.Environment.SpecialFolder.Personal);
            return System.IO.Path.Combine(folder, DbName);
        }
    }
    }


using System.Net.Http;
using System.Threading.Tasks;
using PlantillaDesktopAppAndroidIOS.Model;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace PlantillaDesktopAppAndroidIOS.Service
{
    public class WebServices
    {
        //GET Method
        public HttpResponse Get(string Url)
        {
            // Create a request using a URL that can receive a post.
            var request = WebRequest.Create(Url);
            request.ContentType = "application/json";
            request.Method = "GET";

            // Get the response.
            using (HttpWebResponse httpResponse = request.GetResponse() as HttpWebResponse)
            {
                // Display the status.
                return BuildResponse(httpResponse);
            }
        }


        // Helper method to build HttpResponse from HttpWebResponse
        private static HttpResponse BuildResponse(HttpWebResponse httpResponse)
        {
            // Get the stream containing content returned by the server.
            using (StreamReader reader = new StreamReader(httpResponse.GetResponseStream()))
            {
                // Read the content.
                var content = reader.ReadToEnd();
                // Return the content.
                var response = new HttpResponse
                {
                    Content = content,
                    HttpStatusCode = httpResponse.StatusCode
                };
                // retorno de la respuesta
                return response;
            }
        }

        //GET Method Async
        public async Task<HttpResponse> GetAsync(string Url)
        {
            // Create a request using a URL that can receive a post.
            var request = WebRequest.Create(Url);
            // Set the ContentType property of the WebRequest.
            request.ContentType = "application/json";
            // Set the Method property of the WebRequest.
            request.Method = "GET";
            // Get the response.
            using (HttpWebResponse httpResponse = await request.GetResponseAsync() as HttpWebResponse)
            {
                // Display the status.
                return BuildResponse(httpResponse);
            }
        }
    }
}

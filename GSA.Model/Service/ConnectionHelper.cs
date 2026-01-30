using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using GSA.Model;
using System.Security.Policy;
using GSA.Dao;

namespace GSA.Service
{
    public class ConnectionHelper
    {
        public static async Task<bool> Test(string protocol = null, string server = null, string port = null)
        {
            var _protocol = protocol ?? DbConfig.Protocol;
            var _server = server ?? DbConfig.ServerName;
            var _port = port ?? DbConfig.PortAPI;

            var url = $"{_protocol}://{_server}:{_port}/api/province/1";

            try
            {
                using (var httpClient = new HttpClient() { Timeout = TimeSpan.FromSeconds(10) })
                {
                    var response = await httpClient.GetAsync(url);
                    var feed = await response.Content.ReadAsStringAsync();
                    var data = JsonConvert.DeserializeObject<Province>(feed);

                    if (data != null)
                        return true;
                }
            }
            catch (Exception)
            {
            }

            return false;
        }

    }
}

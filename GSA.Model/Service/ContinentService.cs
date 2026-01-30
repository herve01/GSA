using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using GSA.Model.Inscription;
using GSA.Model;

namespace GSA.Service
{
    public class ContinentService
    {

        public static async Task<List<Continent>> GetAllAsync()
        {
            try
            {
                using(var httpClient = new HttpClient() { Timeout = TimeSpan.FromSeconds(600)})
                {
                    var response = await httpClient.GetAsync(Config.RemoteUrl + "/continent");
                    var feed = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<List<Continent>>(feed);
                }
            }
            catch (Exception)
            {
            }

            return null;
        }

        public static async Task<Continent> GetAsync(int id)
        {
            try
            {
                using (var httpClient = new HttpClient() { Timeout = TimeSpan.FromSeconds(600)})
                {
                    var response = await httpClient.GetAsync(Config.RemoteUrl + "/continent/" + id);
                    var feed = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<Continent>(feed);
                }
            }
            catch (Exception)
            {
            }

            return null;
        }

    }
}

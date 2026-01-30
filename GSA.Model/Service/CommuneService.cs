using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using GSA.Model;

namespace GSA.Service
{
    public class CommuneService
    {
        public static async Task<Commune> GetAsync(int id)
        {
            try
            {
                using (var httpClient = new HttpClient() { Timeout = TimeSpan.FromSeconds(600)})
                {
                    var response = await httpClient.GetAsync(Config.RemoteUrl + "/commune/" + id);
                    var feed = await response.Content.ReadAsStringAsync();
                    var data = JsonConvert.DeserializeObject<Commune>(feed);

                    return data;
                }
            }
            catch (Exception)
            {
            }

            return null;
        }

        public static async Task<string> GetMapAsync(Commune commune)
        {
            try
            {
                using (var httpClient = new HttpClient() { Timeout = TimeSpan.FromSeconds(600)})
                {
                    var response = await httpClient.GetAsync(Config.RemoteUrl + "/commune/" + commune.Id + "/map");
                    var feed = await response.Content.ReadAsStringAsync();
                    var data = JsonConvert.DeserializeObject<string>(feed);

                    return data;
                }
            }
            catch (Exception)
            {
            }

            return string.Empty;
        }

        public static async Task<List<Commune>> GetAllAsync()
        {
            try
            {
                using(var httpClient = new HttpClient() { Timeout = TimeSpan.FromSeconds(600)})
                {
                    var response = await httpClient.GetAsync(Config.RemoteUrl + "/commune");
                    var feed = await response.Content.ReadAsStringAsync();
                    var data = JsonConvert.DeserializeObject<List<Commune>>(feed);

                    return data;
                }
            }
            catch (Exception)
            {
            }

            return null;
        }

        public static async Task<List<Commune>> GetAllAsync(Territoire territoire)
        {
            var list = new List<Commune>();
            try
            {
                using (var httpClient = new HttpClient() { Timeout = TimeSpan.FromSeconds(600)})
                {
                    var url = $"{Config.RemoteUrl}/territoire/{territoire.Id}/commune";
                    var response = await httpClient.GetAsync(url);

                    var feed = await response.Content.ReadAsStringAsync();
                    var data = JsonConvert.DeserializeObject<List<Commune>>(feed);
                 
                    data.ForEach(x =>
                    {
                        x.Zone = territoire;
                    });

                    return data;
                }
            }
            catch (Exception)
            {
            }

            return list;
        }

    }
}

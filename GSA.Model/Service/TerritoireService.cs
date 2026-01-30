using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Net.Http;
using System.Threading.Tasks;
using GSA.Model;
using GSA.Model.Helper;

namespace GSA.Service
{
    public class TerritoireService
    {
        public static async Task<Territoire> GetAsync(int id)
        {
            try
            {
                using (var httpClient = new HttpClient() { Timeout = TimeSpan.FromSeconds(600)})
                {
                    var response = await httpClient.GetAsync(Config.RemoteUrl + "/territoire/" + id);
                    var feed = await response.Content.ReadAsStringAsync();
                    var data = JsonConvert.DeserializeObject<Territoire>(feed);

                    ObjectProcessor.Restore(data);

                    return data;
                }
            }
            catch (Exception)
            {
            }

            return null;
        }

        public static async Task<Territoire> GetAsync(string nom)
        {
            try
            {
                using (var httpClient = new HttpClient() { Timeout = TimeSpan.FromSeconds(600)})
                {
                    var response = await httpClient.GetAsync(Config.RemoteUrl + "/territoire/nom:" + nom);
                    var feed = await response.Content.ReadAsStringAsync();
                    var data = JsonConvert.DeserializeObject<Territoire>(feed);

                    ObjectProcessor.Restore(data);

                    return data;
                }
            }
            catch (Exception)
            {
            }

            return null;
        }

        public static async Task<string> GetMapAsync(Territoire territoire)
        {
            try
            {
                using (var httpClient = new HttpClient() { Timeout = TimeSpan.FromSeconds(600)})
                {
                    var response = await httpClient.GetAsync(Config.RemoteUrl + "/territoire/" + territoire.Id + "/map");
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

        public static async Task<List<Territoire>> GetAllAsync()
        {
            try
            {
                using(var httpClient = new HttpClient() { Timeout = TimeSpan.FromSeconds(600)})
                {
                    var response = await httpClient.GetAsync(Config.RemoteUrl + "/territoire");
                    var feed = await response.Content.ReadAsStringAsync();
                    var data = JsonConvert.DeserializeObject<List<Territoire>>(feed);

                    data.ForEach(x => ObjectProcessor.Restore(x));

                    return data;
                }
            }
            catch (Exception)
            {
            }

            return null;
        }

        public static async Task<List<Territoire>> GetAllAsync(Province province)
        {
            var list = new List<Territoire>();
            try
            {
                using (var httpClient = new HttpClient() { Timeout = TimeSpan.FromSeconds(600)})
                {
                    var url = $"{Config.RemoteUrl}/province/{province.Id}/territoire";
                    var response = await httpClient.GetAsync(url);

                    var feed = await response.Content.ReadAsStringAsync();
                    var data = JsonConvert.DeserializeObject<List<Territoire>>(feed);
                 
                    data.ForEach(x =>
                    {
                        x.Province = province;
                        ObjectProcessor.Restore(x);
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

using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using GSA.Model;
using GSA.Model.Helper;

namespace GSA.Service
{
    public class ProvinceService
    {
        public static async Task<Province> GetAsync(int id)
        {
            try
            {
                using (var httpClient = new HttpClient() { Timeout = TimeSpan.FromSeconds(600)})
                {
                    var response = await httpClient.GetAsync(Config.RemoteUrl + "/province/" + id);
                    var feed = await response.Content.ReadAsStringAsync();
                    var data = JsonConvert.DeserializeObject<Province>(feed);

                    ObjectProcessor.Restore(data);

                    return data;
                }
            }
            catch (Exception)
            {
            }

            return null;
        }

        public static async Task<string> GetMapAsync(Province province)
        {
            try
            {
                using (var httpClient = new HttpClient() { Timeout = TimeSpan.FromSeconds(600)})
                {
                    var response = await httpClient.GetAsync(Config.RemoteUrl + "/province/" + province.Id + "/map");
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

        public static async Task<List<Province>> GetAllAsync(bool withTerritories = false)
        {
            try
            {
                using(var httpClient = new HttpClient() { Timeout = TimeSpan.FromSeconds(600)})
                {
                    var response = withTerritories ? await httpClient.GetAsync(Config.RemoteUrl + "/province") :
                        await httpClient.GetAsync($"{Config.RemoteUrl}/province/with_territories:{withTerritories}");
                    var feed = await response.Content.ReadAsStringAsync();
                    var data = JsonConvert.DeserializeObject<List<Province>>(feed);

                    data.ForEach(x => ObjectProcessor.Restore(x));

                    return data;
                }
            }
            catch (Exception)
            {
            }

            return null;
        }

    }
}

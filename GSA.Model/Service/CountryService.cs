using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using GSA.Model;

namespace GSA.Service
{
    public class CountryService
    {
        public static async Task<List<Country>> GetAllAsync()
        {
            try
            {
                using(var httpClient = new HttpClient() { Timeout = TimeSpan.FromSeconds(600)})
                {
                    var response = await httpClient.GetAsync(Config.RemoteUrl + "/country");
                    var feed = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<List<Country>>(feed);
                }
            }
            catch (Exception)
            {
            }

            return null;
        }

        public static async Task<Country> GetAsync(string code)
        {
            try
            {
                using (var httpClient = new HttpClient() { Timeout = TimeSpan.FromSeconds(600)})
                {
                    var url = string.Format("{0}/country/{1}", Config.RemoteUrl, code);
                    var response = await httpClient.GetAsync(url);

                    var feed = await response.Content.ReadAsStringAsync();
                    var data = JsonConvert.DeserializeObject<Country>(feed);

                    return data;
                }
            }
            catch (Exception)
            {
            }

            return null;
        }

        public static async Task<List<Country>> GetAllAsync(Continent continent)
        {
            try
            {
                using (var httpClient = new HttpClient() { Timeout = TimeSpan.FromSeconds(600)})
                {
                    var response = await httpClient.GetAsync($"{Config.RemoteUrl}/continent/{continent.Id}/country");
                    var feed = await response.Content.ReadAsStringAsync();
                    var data = JsonConvert.DeserializeObject<List<Country>>(feed);
                    data.ForEach(x => x.Continent = continent);

                    return data;    
                }
            }
            catch (Exception)
            {
            }

            return new List<Country>();
        }

    }
}

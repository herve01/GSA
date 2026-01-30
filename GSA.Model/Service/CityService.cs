using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using GSA.Model;

namespace GSA.Service
{
    public class CityService
    {
        public static async Task<List<City>> GetAllAsync()
        {
            try
            {
                using(var httpClient = new HttpClient() { Timeout = TimeSpan.FromSeconds(600)})
                {
                    var response = await httpClient.GetAsync(Config.RemoteUrl + "/city");
                    var feed = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<List<City>>(feed);
                }
            }
            catch (Exception)
            {
            }

            return null;
        }

        public static async Task<City> GetAsync(int id)
        {
            try
            {
                using (var httpClient = new HttpClient() { Timeout = TimeSpan.FromSeconds(600)})
                {
                    var url = string.Format("{0}/city/{1}", Config.RemoteUrl, id);
                    var response = await httpClient.GetAsync(url);

                    var feed = await response.Content.ReadAsStringAsync();
                    var data = JsonConvert.DeserializeObject<City>(feed);

                    return data;
                }
            }
            catch (Exception)
            {
            }

            return null;
        }

        public static async Task<List<City>> GetAllAsync(Country country)
        {
            try
            {
                using (var httpClient = new HttpClient() { Timeout = TimeSpan.FromSeconds(600)})
                {
                    var response = await httpClient.GetAsync($"{Config.RemoteUrl}/country/{country.Id}/city");
                    var feed = await response.Content.ReadAsStringAsync();
                    var data = JsonConvert.DeserializeObject<List<City>>(feed);
                    data.ForEach(x => x.Country = country);

                    return data;    
                }
            }
            catch (Exception)
            {
            }

            return new List<City>();
        }

    }
}

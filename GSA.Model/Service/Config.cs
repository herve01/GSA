using System.Text.Json;

namespace GSA.Service
{
    public class Config
    {
        public static string RemoteUrl = "http://localhost:2910/api";
        //public static string RemoteUrl = "https://localhost:7209/api";
        //public static string RemoteUrl = "http://localhost:5028/api";

        public static JsonSerializerOptions SerializerOptions = new JsonSerializerOptions
        {
            //IgnoreReadOnlyFields = true,
            IgnoreReadOnlyProperties = true,
        };
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using WeatherCli.Models;
using System.Linq.Expressions;

namespace WeatherCli.Services
{
    public class WeatherService
    {
        static HttpClient client = new HttpClient();

        public async Task<Coordinates> FindCoordinates(string city)
        {
            string url = $"https://geocoding-api.open-meteo.com/v1/search?name={city}&count=1&language=fr&format=json";
            HttpResponseMessage response = await client.GetAsync(url);

            string json = await response.Content.ReadAsStringAsync();
            JsonDocument doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            try 
            {
                JsonElement results = root.GetProperty("results");

                var coordinates = new Coordinates();
                coordinates.Latitude = results[0].GetProperty("latitude").GetDouble();
                coordinates.Longitude = results[0].GetProperty("longitude").GetDouble();

                return coordinates;
            }
            catch 
            {
                throw new Exception("Ville introuvable");
            }

        }

        public void CallWeatherApi(double latitude, double longitude) 
        { 

        }

        public void GetWeather(string city)
        {
           
        }


    }
}

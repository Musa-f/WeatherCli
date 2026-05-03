using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WeatherCli.Models;
using WeatherCli.Services;

namespace WeatherCli
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("Je souhaite afficher la météo de...");
            string city = Console.ReadLine();

            WeatherService service = new WeatherService();
            Coordinates result = await service.FindCoordinates(city);

            Console.WriteLine(result.Latitude);
        }
        

    }
}

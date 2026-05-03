using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WeatherCli.Models
{
    internal class WeatherState
    {
        public string City { get; set; }
        public double Temperature { get; set; }
        public double WindSpeed { get; set; }
    }
}

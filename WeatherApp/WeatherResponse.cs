using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WeatherApp
{
    public class WeatherResponse
    {
        public Weather[] weather { get; set; }
        public Main main { get; set; }
        public string name { get; set; }
    }
    public class Main
    {
        public float temp { get; set; }
    }
    public class Weather
    {
        public string description { get; set; }
    }



}

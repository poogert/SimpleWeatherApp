using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WeatherApp
{
    public class JsonTextClass {
        public Product product { get; set; }
        public bool inStock { get; set; }
        public WarehouseLocation warehouseLocation { get; set; }
    }

    public class Product
    {
        public int id { get; set; }
        public string name { get; set; }
        public double price { get; set; }
        public string[] tags { get; set; }
    }
    public class WarehouseLocation 
    {
    public string city { get; set; }
    public int zip { get; set; }    
    }
}

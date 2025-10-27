using System;
using System.Windows.Forms;
using System.Net.Http;
using Newtonsoft.Json;
using System.Configuration;


namespace WeatherApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private async void getWeatherButton_Click(object sender, EventArgs e)
        {
            string city = cityTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(city) ) {
                MessageBox.Show("enter a city");
            }

            string apiKey = ConfigurationManager.AppSettings["API_KEY"]; // hidden api key in settings
            string apiUrl = $"https://api.openweathermap.org/data/2.5/weather?q={city}&appid={apiKey}&units=imperial";
            // get

            try {
                using (HttpClient client = new HttpClient()) 
                { 
                    HttpResponseMessage response = await client.GetAsync(apiUrl);

                    if (response.IsSuccessStatusCode) // if client responds
                    {
                        string json = await response.Content.ReadAsStringAsync();
                        WeatherResponse weatherData = JsonConvert.DeserializeObject<WeatherResponse>(json);

                        tempLabel.Text = $"Temperature: {weatherData.main.temp}";
                        descLabel.Text = $"The weather is \"{weatherData.weather[0].description.ToUpper()}\" in \"{city.ToUpper()}\"";

                    }
                    else // error
                    {
                        MessageBox.Show("Failed to get weather data.");
                    }  
                }
            }
            catch (Exception ex) {
            MessageBox.Show(ex.Message);
            }
        }
    }
}

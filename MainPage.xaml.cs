using Newtonsoft.Json;
using System;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;

namespace lab3_Prabu
{
    public sealed partial class MainPage : Page
    {
        private LeanComms serial;
        private MbedDevice mbedDevice;

        public MainPage()
        {
            this.InitializeComponent();
            mbedDevice = new MbedDevice();
            serial = new LeanComms(mbedDevice);
        }

        private void LED_ON_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var jsonMessage = new
                {
                    LED = "Y" // Turn LED ON
                };

                string jsonString = JsonConvert.SerializeObject(jsonMessage);
                serial.WriteSerial(jsonString + "\r\n");

                // Display message on the UWP app
                MessageTextBlock.Text = "HELLO LIGHT IS ON";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error: " + ex.Message);
            }
        }

        private void LED_OFF_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var jsonMessage = new
                {
                    LED = "N" // Turn LED OFF
                };

                string jsonString = JsonConvert.SerializeObject(jsonMessage);
                serial.WriteSerial(jsonString + "\r\n");

                // Display message on the UWP app
                MessageTextBlock.Text = "HELLO LIGHT IS OFF";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error: " + ex.Message);
            }
        }
    }
}

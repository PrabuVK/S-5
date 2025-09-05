using System;
using System.IO;
using System.IO.Ports;
using System.Threading.Tasks;
using Windows.Storage.Streams;

public class LeanComms
{
    private SerialPort serialPort;

    // Constructor that accepts an MbedDevice (or you can initialize a device directly)
    public LeanComms(MbedDevice mbedDevice)
    {
        // Assuming MbedDevice has a property to get the COM port or use a default one
        string comPort = mbedDevice.GetComPort(); // This is just a placeholder, adapt it as necessary
        serialPort = new SerialPort(comPort, 115200);  // Adjust the baud rate if needed
        serialPort.Open();
    }

    // Method to write data via serial communication
    public async void WriteSerial(string message)
    {
        if (serialPort.IsOpen)
        {
            // Call the asynchronous method to write the message
            await WriteAsync(message);
        }
    }

    // Asynchronous method to handle writing via serial communication
    public async Task WriteAsync(string message)
    {
        try
        {
            // Ensure the port is open before writing
            if (serialPort.IsOpen)
            {
                // Convert message into bytes and send asynchronously
                IOutputStream outputStream = serialPort.BaseStream.AsOutputStream();  // Convert to IOutputStream
                DataWriter dataWriter = new DataWriter(outputStream);
                dataWriter.WriteString(message);  // Write the message to the data stream
                await dataWriter.StoreAsync();    // Asynchronously store and send the message
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine("Error writing to serial port: " + ex.Message);
        }
    }

    // Optional: Method to read data (if needed)
    public string ReadSerial()
    {
        if (serialPort.IsOpen)
        {
            return serialPort.ReadLine();
        }
        return null;
    }
}

// Assuming MbedDevice class is something like this:
public class MbedDevice
{

    public string GetComPort()
    {
        return "COM8";
    }
}
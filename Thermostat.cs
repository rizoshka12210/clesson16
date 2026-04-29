public class Thermostat : IDevice
{
    public double Temperature { get; set; }

    public void TurnOn()
    {
        Console.WriteLine("Thermostat is ON");
    }

    public void TurnOff()
    {
        Console.WriteLine("Thermostat is OFF");
    }

    public void SetTemperature(double temp)
    {
        Temperature = temp;
        Console.WriteLine($"Temperature set to {Temperature}°C");
    }
}
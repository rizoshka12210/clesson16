public class Lamp : IDevice
{
    public int Brightness { get; set; }

    public void TurnOn()
    {
        Console.WriteLine("Lamp is ON");
    }

    public void TurnOff()
    {
        Console.WriteLine("Lamp is OFF");
    }

    public void SetBrightness(int level)
    {
        Brightness = level;
        Console.WriteLine($"Brightness set to {Brightness}");
    }
}
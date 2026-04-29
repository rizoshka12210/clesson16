public class Lock : IDevice
{
    public bool IsLocked { get; private set; }

    public void TurnOn()
    {
        IsLocked = true;
        Console.WriteLine("Lock is LOCKED");
    }

    public void TurnOff()
    {
        IsLocked = false;
        Console.WriteLine("Lock is UNLOCKED");
    }

    public void CheckStatus()
    {
        Console.WriteLine(IsLocked ? "Locked" : "Unlocked");
    }
}
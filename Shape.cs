public abstract class Shape
{
    public abstract double CalculateArea();
    
    public virtual void PrintDescription()
    {
        Console.WriteLine("This is a geometric shape.");
    }
}
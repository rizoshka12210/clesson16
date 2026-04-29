public class Circle : Shape
{
    public double Radius { get; set; }

    public Circle(double radius)
    {
        Radius = radius;
    }

    public override double CalculateArea()
    {
        return 3.14 * Radius * Radius;
    }

    public override void PrintDescription()
    {
        Console.WriteLine("This is a circle.");
    }
}
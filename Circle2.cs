public class Circle2 : Shape2
{
    private double radius;

    public Circle2(string color, double radius)
        : base(color)
    {
        this.radius = radius;
    }

    public double GetArea()
    {
        return Math.PI * radius * radius;
    }
}
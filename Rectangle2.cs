public class Rectangle2 : Shape2
{
    private double length;
    private double width;

    public Rectangle2(string color, double length, double width)
        : base(color)
    {
        this.length = length;
        this.width = width;
    }

    public double GetArea()
    {
        return length * width;
    }
}

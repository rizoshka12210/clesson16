public class Car : IMovable
{
    private string Color{get;set;}
    private double Speed{get;set;}
    private string Model{get;set;}
    public Car(string color,double speed,string model)
    {
        Color = color;
        Speed = speed;
        Model = model;
    }
    public void MoveLeft()
    {
        System.Console.WriteLine("The car is moving left");
    }
    public void MoveRight()
    {
        System.Console.WriteLine("The car is moving right");
    }

}
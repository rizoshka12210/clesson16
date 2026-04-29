public class Bus : IMovable
{
    private string Color{get;set;}
    private double Speed{get;set;}
    private string Model{get;set;}
    public Bus(string color,double speed,string model)
    {
        Color = color;
        Speed = speed;
        Model = model;
    }
    public void MoveLeft()
    {
        System.Console.WriteLine("The bus is moving to left");
    }
    public void MoveRight()
    {
        System.Console.WriteLine("The bus is moving to right");
    }
}
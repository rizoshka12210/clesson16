public class Person
{
    public int Age { get; set; }

    public void Greet()
    {
        Console.WriteLine("Hello!");
    }

    public void SetAge(int age)
    {
        Age = age;
    }

    public void ShowAge()
    {
        Console.WriteLine($"My age is {Age} years old");
    }
}
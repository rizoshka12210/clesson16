//1
// Shape shape = new Circle(5);
// shape.PrintDescription();
// Console.WriteLine("Area: " + shape.CalculateArea());
// Shape shape1 = new Rectangle(5,10);
// shape1.PrintDescription();
// Console.WriteLine("Area: " + shape1.CalculateArea());

//2
// Car car = new Car("red",45.7,"ferrari");
// car.MoveLeft();
// car.MoveRight();
// Bus bus = new Bus("Yellow",20.4,"school bus");
// bus.MoveLeft();
// bus.MoveRight();


//3
// BankAccount account = new BankAccount(1234342,2000,"Rizo");
// account.TopUp(500);
// account.Withdraw(300);
// account.PrintStatement();


//4
// Library library = new Library("Central Library");
// Book book1 = new Book("C# Basics", "John Doe", 2020);
// Book book2 = new Book("OOP Concepts", "Jane Smith", 2018);
// library.AddBook(book1);
// library.AddBook(book2);
// var foundBook = library.SearchBook("C# Basics");
// if (foundBook != null)
// {
//     Console.WriteLine($"Найдена книга: {foundBook.Title}, Автор: {foundBook.Author}");
// }
// library.RemoveBook(book1);



//Hometask
//1
// Person person = new Person();
// person.Greet();

// Student student = new Student();
// student.Greet();
// student.SetAge(21);
// student.ShowAge();
// student.Study();

// student.Greet();
// student.Explain();


//2
// Rectangle2 rect = new Rectangle2("Red", 5, 3);
// Circle2 circle = new Circle2("Blue", 2.5);

// Console.WriteLine($"Rectangle color: {rect.GetColor()}, Area: {rect.GetArea()}");
// Console.WriteLine($"Circle color: {circle.GetColor()}, Area: {circle.GetArea()}");


//3
IDevice lamp = new Lamp();
IDevice thermostat = new Thermostat();
IDevice doorLock = new Lock();

lamp.TurnOn();
lamp.TurnOff();

thermostat.TurnOn();
thermostat.TurnOff();

doorLock.TurnOn();
doorLock.TurnOff();

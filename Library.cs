public class Library
{
    public string Name { get; set; }
    public List<Book> Books { get; set; }
    public Library()
    {
        Books = new List<Book>();
    }
    public Library(string name)
    {
        Name = name;
        Books = new List<Book>();
    }
    public void AddBook(Book book)
    {
        Books.Add(book);
    }
    public void RemoveBook(Book book)
    {
        Books.Remove(book);
    }
    public Book SearchBook(string title)
    {
        return Books.FirstOrDefault(b => b.Title.Equals(title, StringComparison.OrdinalIgnoreCase));
    }
}
namespace Library_SOLID_Challenge
{
    public class Book : ILibraryItem, IBorrowable
    {
        public int Id { get; set; }
        public string Title { get; set; }

        public Book (int id, string title)
        {
            Id = id;
            Title = title;
        }

        public void Borrow() => Console.WriteLine($"Emprestimo realizado");
    }
}

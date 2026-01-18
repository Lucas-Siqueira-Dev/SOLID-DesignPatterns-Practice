namespace Library_SOLID_Challenge
{
    public class Ebook : ILibraryItem
    {
        public int Id { get; set; }
        public string Title { get; set; }

        public Ebook(int id, string title)
        {
            Id = id;
            Title = title;
        }
    }
}

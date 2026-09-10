namespace LibrarySystemObjective4
{
    public class Program
    {
        static void Main(string[] args)
        {
            Author author1 = new Author("George James", new DateTime(1993, 6, 25));
            Author author2 = new Author("Hamond Ablaelas", new DateTime(1995, 9, 21));

            Book book1 = new Book("Book Masters guide to books", "123-4-56-789012-3", 2009, author1);
            Book book2 = new Book("Running in the snow", "123-4-56-789012-4", 2020, author2);

            Libary library = new Libary("Central Library");

            library.AddBook(book1);
            library.AddBook(book2);

            library.ListBooks();

        }
    }
}

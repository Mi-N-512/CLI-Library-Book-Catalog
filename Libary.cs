using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystemObjective4
{
    public class Libary
    {
        public string Name;
        public List<Book> Books;

        public Libary()
        {
            Name = "Unnamed Library";
            Books = new List<Book>();
        }

        public Libary(string name)
        {
            Name = name;
            Books = new List<Book>();
        }

        // AddBook method
        public void AddBook(Book book)
        {
            Books.Add(book);
        }

        // ListBooks method
        public void ListBooks()
        {
            foreach (var book in Books)
            {
                Console.WriteLine($"Title: {book.title}, ISBN: {book.ISBN}, Year: {book.publicationYear}, Author: {book.Author.Name}, Author DOB: {book.Author.DateOfBirth.ToShortDateString()}");
            }
        }

    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystemObjective4
{
    public class Book
    {
        public string title;
        public string ISBN;
        public int publicationYear;
        public Author Author;

        public Book()
        {
            title = string.Empty;
            ISBN = string.Empty;
            publicationYear = 0;
            Author = null;
        }

        public Book(string title, string isbn, int publicationYear, Author author)
        {
            this.title = title;
            this.ISBN = isbn;
            this.publicationYear = publicationYear;
            this.Author = author;
        }
    }


}

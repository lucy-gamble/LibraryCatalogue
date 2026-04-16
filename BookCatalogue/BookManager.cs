using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookCatalogue
{
    internal class BookManager
    {
        FileManager fm = new FileManager();
        List<Book> books = new List<Book>();

        public void LoadBooks()
        {
            books = fm.LoadBooks();
        }
    
        public void SaveBooks(List<Book> books)
        {
            fm.SaveBooks(books);
        }
    
        public bool AddBook(Book book)
        {
            if (books.Any(b => b.ISBN == book.ISBN))
                return false; // Book with same ISBN already exists
            books.Add(book);
            SaveBooks(books);
            return true;
        }
        public bool RemoveBook(string isbn)
        {
            var book = books.FirstOrDefault(b => b.ISBN == isbn);
            if (book == null)
                return false; // Book not found
            books.Remove(book);
            SaveBooks(books);
            return true;
        }
    }
}

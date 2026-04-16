using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace BookCatalogue
{
    internal class FileManager
    {
        private string filePath = "C:\\Users\\lugam\\OneDrive - Dublin Business School (DBS)\\DSA\\BookCatalogue\\books.txt";

        public void SaveBooks(List<Book> books)
        {
            var lines = books.Select(b => $"{b.ISBN}/{b.Title}/{b.Year}/{b.Publisher}/{b.Author}/{b.isBorrowed}/{b.isReserved}/{b.Due}");
            System.IO.File.WriteAllLines(filePath, lines);
        }
        public List<Book> LoadBooks()
        {
            if (!System.IO.File.Exists(filePath))
                return new List<Book>();
            var lines = System.IO.File.ReadAllLines(filePath);
            return lines.Select(line => new Book().FromString(line)).ToList();
        }
    }
}
